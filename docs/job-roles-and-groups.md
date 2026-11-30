# Specification: Job Roles and Groups

## User roles

- Add one job role per user: `tester`, `databaseAdministrator`, `devOps`, `developer`, or `manager` (case-insensitive input is normalized to these values).
- Keep the existing user/admin authorization role separate and unchanged.
- Assign `tester` to existing users during migration and to new users when no job role is supplied.
- Allow admins to change a user's job role.
- Reject a job-role change with `409 Conflict` if any group exists for the user's current job role. Setting the same role succeeds.
- Return the job role in user responses.

## Groups

- Each group has a name and exactly one job role.
- Membership is automatic: a group contains all users with its job role. Manual membership changes are not supported.
- Creating, deleting, or changing users updates visible membership automatically. Changing a group's role also changes its membership.
- Admins can create, update, and delete groups; both users and admins can view groups and members.
- Deleting a group does not delete users.

## Proposed API

| Method | Endpoint | Purpose |
|---|---|---|
| `PUT` | `/v1/users/{id}/job-role` | Change a user's job role |
| `POST` | `/v1/groups` | Create a group |
| `GET` | `/v1/groups` | List groups, paginated |
| `GET` | `/v1/groups/{id}` | Get a group |
| `PUT` | `/v1/groups/{id}` | Set its name and job role |
| `DELETE` | `/v1/groups/{id}` | Delete a group |
| `GET` | `/v1/groups/{id}/users` | List matching users, paginated |

Return `400` for invalid input, `404` for missing resources, and `401`/`403` for authentication/authorization failures. Use the existing Problem Details formats for errors.

Role-change checks and updates must be atomic.

`PUT /v1/groups/{id}` requires both `name` and `jobRole` in its JSON body. Missing, null, blank, or unsupported values return `400` without changing the group. A name-only change preserves membership; a job-role change replaces the visible members with users matching the new role and does not change those users' roles. A successful update returns `200` with the updated `id`, `name`, and `jobRole`.

Group names are not required to be unique and have no configured length limit. Group and member collections are paginated.

## Acceptance checks

- Migration preserves existing users and authorization roles and assigns `tester`.
- Group membership reflects matching roles, including after user and group changes.
- A role change is rejected while a group exists for the old role; it succeeds after those groups are removed or changed.
- Existing user APIs and authorization behavior remain compatible.
- The existing `UserRole.cs` represents authorization, and `UserRequests.cs` does not currently allow changing it.

## Open decisions

- Group-name uniqueness and length constraints still need agreement.
