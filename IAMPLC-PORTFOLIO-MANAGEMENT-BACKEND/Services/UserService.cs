using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using PortfolioManagement.DTOs;
using PortfolioManagement.Helpers;
using PortfolioManagement.Models;

namespace PortfolioManagement.Services
{
    /// <summary>
    /// What the logged-in shell needs: project info, the user's menus (UNIT.MENU / USER_MENU)
    /// and changing own password. User administration stays in the User Management System.
    /// </summary>
    public class UserService
    {
        private readonly IConfiguration _configuration;

        public UserService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new OracleConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        public async Task<bool> UpdateUserPasswordAsync(string userId, string oldPassword, string newPassword)
        {
            using var conn = CreateConnection();

            var user = await conn.QueryFirstOrDefaultAsync<UserInfo>(
                @"SELECT USER_ID, USER_PASS
                  FROM USER_INFO
                  WHERE TRIM(USER_ID) = TRIM(:UserId)",
                new { UserId = userId });

            if (user == null)
                throw new Exception("User not found");

            if (AESEncryption.Encrypt(oldPassword) != user.USER_PASS)
                throw new Exception("Old password is incorrect");

            var rows = await conn.ExecuteAsync(@"
                UPDATE USER_INFO
                SET USER_PASS = :NewPass,
                    PASS_CHANGE_DATE = SYSDATE
                WHERE TRIM(USER_ID) = TRIM(:UserId)",
                new { NewPass = AESEncryption.Encrypt(newPassword), UserId = userId });

            return rows > 0;
        }

        public async Task<List<MenuDto>> GetUserMenusAsync(string userId, int projectId)
        {
            using var conn = CreateConnection();

            var projectCheck = await conn.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*)
                  FROM USER_PROJECT
                  WHERE PROJECT_ID = :ProjectId
                    AND TRIM(USER_ID) = TRIM(:UserId)
                    AND VALID IS NULL",
                new { ProjectId = projectId, UserId = userId });

            if (projectCheck == 0)
                throw new Exception("User does not have access to this project.");

            var parentMenus = await conn.QueryAsync<ParentMenuDto>(
                @"SELECT M_ID AS ParentId, M_NAME AS MenuName, M_URL AS MenuLink
                  FROM MENU
                  WHERE M_ID IN (
                      SELECT DISTINCT M_PARENT_ID
                      FROM MENU
                      WHERE M_ID IN (
                          SELECT M_ID
                          FROM USER_MENU
                          WHERE USER_ID = :UserId
                            AND VALID IS NULL
                      )
                      AND VALID = 'Y'
                      AND M_PARENT_ID <> 0
                      AND PROJECT_ID = :ProjectId
                  )
                  AND VALID = 'Y'
                  AND PROJECT_ID = :ProjectId
                  ORDER BY M_ID",
                new { UserId = userId, ProjectId = projectId });

            var result = new List<MenuDto>();

            foreach (var parent in parentMenus)
            {
                var children = await conn.QueryAsync<ChildMenuDto>(
                    @"SELECT M.M_ID AS MenuId, M.M_NAME AS MenuName, M.M_URL AS MenuLink
                      FROM MENU M
                      WHERE M.M_PARENT_ID = :ParentId
                        AND M.PROJECT_ID = :ProjectId
                        AND M.VALID = 'Y'
                        AND EXISTS (
                            SELECT 1
                            FROM USER_MENU UM
                            WHERE UM.M_ID = M.M_ID
                              AND UM.USER_ID = :UserId
                              AND UM.VALID IS NULL
                        )
                      ORDER BY M.M_ID",
                    new { ParentId = parent.ParentId, ProjectId = projectId, UserId = userId });

                result.Add(new MenuDto
                {
                    ParentId = parent.ParentId,
                    MenuName = parent.MenuName,
                    MenuLink = parent.MenuLink,
                    Children = children.ToList()
                });
            }

            return result;
        }

        public async Task<ProjectDto?> GetProjectByIdAsync(int projectId)
        {
            using var conn = CreateConnection();

            return await conn.QueryFirstOrDefaultAsync<ProjectDto>(
                @"SELECT ID, NAME, URL, VALID, PROJECT_DESC, DEVELOPED_BY, START_DT
                  FROM PROJECTS
                  WHERE ID = :ProjectId AND VALID = 'Y'",
                new { ProjectId = projectId });
        }
    }
}
