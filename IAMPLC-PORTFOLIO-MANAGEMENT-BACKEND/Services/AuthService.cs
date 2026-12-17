using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Dapper;
using Microsoft.IdentityModel.Tokens;
using Oracle.ManagedDataAccess.Client;
using PortfolioManagement.DTOs;
using PortfolioManagement.Helpers;
using PortfolioManagement.Models;

namespace PortfolioManagement.Services
{
    /// <summary>
    /// Login / logout against the central user tables in schema UNIT
    /// (USER_INFO, USER_PROJECT, LOGINHISTORY) — the same tables the User Management System uses.
    /// </summary>
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        private readonly int _projectId;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
            _projectId = configuration.GetValue<int>("App:ProjectId");
        }

        private IDbConnection CreateConnection()
        {
            return new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto model)
        {
            using var conn = CreateConnection();

            // 1. Active user (USER_STATUS = 'V')
            var user = await conn.QueryFirstOrDefaultAsync<UserInfo>(
                @"SELECT USER_ID, USER_PASS, USER_NM
                  FROM USER_INFO
                  WHERE TRIM(USER_ID) = TRIM(:UserId)
                    AND UPPER(USER_STATUS) = 'V'",
                new { UserId = model.UserId });

            if (user == null)
                throw new Exception("User not found");

            // 2. Password check (same AES as User Management)
            string encryptedInput = AESEncryption.Encrypt(model.Password);
            if (encryptedInput != user.USER_PASS)
                throw new Exception("Invalid credentials");

            // 3. User must be allowed to use the Portfolio project (granted in User Management)
            //    The project id is taken from server config, not trusted from the browser.
            var hasAccess = await conn.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)
                  FROM USER_PROJECT
                  WHERE TRIM(USER_ID) = TRIM(:UserId)
                    AND PROJECT_ID = :ProjectId
                    AND VALID IS NULL",
                new { UserId = user.USER_ID, ProjectId = _projectId });

            if (hasAccess == 0)
                throw new Exception("You do not have access to the Portfolio Management System.");

            // 4. Login history + token
            await SaveLoginHistoryAsync(user.USER_ID, _projectId);

            return new LoginResponseDto
            {
                Token = GenerateJwtToken(user.USER_ID),
                UserId = user.USER_ID.Trim(),
                UserName = user.USER_NM,
                PasswordUpToDate = await IsUserPassUptoDate(user.USER_ID)
            };
        }

        public async Task<int> SaveLoginHistoryAsync(string userId, int projectId)
        {
            using var conn = CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();

            var newId = await conn.ExecuteScalarAsync<int>(
                "SELECT NVL(MAX(ID), 0) + 1 FROM LOGINHISTORY", transaction: tran);

            // Close the user's previous open session for this project
            await conn.ExecuteAsync(@"
                UPDATE LOGINHISTORY
                SET ISONLINE = 0,
                    LOGOUTTIME = SYSDATE
                WHERE USER_ID = :UserId
                  AND PROJECT_ID = :ProjectId
                  AND ISONLINE = 1",
                new { UserId = userId, ProjectId = projectId }, tran);

            await conn.ExecuteAsync(@"
                INSERT INTO LOGINHISTORY
                (ID, USER_ID, LOGINTIME, ISONLINE, LOGIN_BR, LOGIN_BK, PROJECT_ID)
                VALUES (:ID, :UserId, SYSDATE, 1, 'AMC/01', 'IAMCL', :ProjectId)",
                new { ID = newId, UserId = userId, ProjectId = projectId }, tran);

            tran.Commit();
            return newId;
        }

        /// <summary>
        /// Same rule as the User Management System, so both apps behave the same:
        /// PASS_CHANGE_DATE NULL (new user / reset by admin) => must change password.
        /// </summary>
        public async Task<bool> IsUserPassUptoDate(string userId)
        {
            using var conn = CreateConnection();

            var noChangeDate = await conn.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*) FROM USER_INFO
                  WHERE TRIM(USER_ID) = TRIM(:UserId) AND PASS_CHANGE_DATE IS NULL",
                new { UserId = userId });

            if (noChangeDate > 0)
                return false;

            var result = await conn.ExecuteScalarAsync<int>(@"
                SELECT COUNT(*)
                FROM USER_INFO
                WHERE TRIM(USER_ID) = TRIM(:UserId)
                  AND (UPPER(USER_STATUS) = 'V'
                       OR MONTHS_BETWEEN(SYSDATE, PASS_CHANGE_DATE) < 3)",
                new { UserId = userId });

            return result > 0;
        }

        private string GenerateJwtToken(string userId)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");

            var claims = new[]
            {
                new Claim("userId", userId.Trim()),
                new Claim("projectId", _projectId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public Task BlacklistTokenAsync(string token)
        {
            if (!string.IsNullOrWhiteSpace(token))
                TokenStore.BlacklistedTokens[token] = true;
            return Task.CompletedTask;
        }

        public async Task UpdateLogoutTimeAsync(string userId, int projectId)
        {
            using var conn = CreateConnection();

            await conn.ExecuteAsync(@"
                UPDATE LOGINHISTORY
                SET LOGOUTTIME = SYSDATE,
                    ISONLINE = 0
                WHERE ID = (
                    SELECT ID FROM (
                        SELECT ID
                        FROM LOGINHISTORY
                        WHERE USER_ID = :UserId
                          AND PROJECT_ID = :ProjectId
                          AND LOGOUTTIME IS NULL
                        ORDER BY LOGINTIME DESC
                    )
                    WHERE ROWNUM = 1
                )",
                new { UserId = userId, ProjectId = projectId });
        }
    }
}
