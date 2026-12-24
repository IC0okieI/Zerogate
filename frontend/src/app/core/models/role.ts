export class RoleDto {
    public id: string;
    public name: string;
    public description: string;

    constructor(id: string, name: string, description: string) {
        this.id = id;
        this.name = name;
        this.description = description;
    }
}

export class CanCreateProjectsResponse {
    public global: boolean;
    public hasAnyRoleWithCreateProjectsPermission: boolean;
    public rolesWithCreateProjectsPermission: RoleDto[];

    constructor(
        global: boolean,
        hasAnyRoleWithCreateProjectsPermission: boolean,
        rolesWithCreateProjectsPermission: RoleDto[],
    ) {
        this.global = global;
        this.hasAnyRoleWithCreateProjectsPermission = hasAnyRoleWithCreateProjectsPermission;
        this.rolesWithCreateProjectsPermission = rolesWithCreateProjectsPermission;
    }
}
