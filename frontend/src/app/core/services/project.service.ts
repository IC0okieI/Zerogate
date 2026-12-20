import { inject, Injectable } from "@angular/core";
import { BackendService } from "./backend.service";
import { BackendResult } from "../models/backendResult";
import { ProjectDto } from "../models/project";

@Injectable({
    providedIn: 'root',
})
export class ProjectService {
    private backendService = inject(BackendService);

    currentSelectedProject: ProjectDto | null = null;

    async getProjects(): Promise<BackendResult<ProjectDto[]>> {
        return await this.backendService.get<ProjectDto[]>('projects');
    }

    async createProject(name: string, nameOnDisk: string): Promise<BackendResult<ProjectDto>> {
        let body = {
            "name": name,
            "nameOnDisk": nameOnDisk
        }

        return await this.backendService.post<ProjectDto>('projects', body);
    }

    async canCreateProjects(): Promise<BackendResult<boolean>> {
        return await this.backendService.get<boolean>('projects/permissions/create');
    }

    async canEditProject(projectId: string): Promise<BackendResult<boolean>> {
        return await this.backendService.get<boolean>(`projects/permissions/edit/${projectId}`);
    }

    async changeProjectName(projectId: string, newName: string): Promise<BackendResult<ProjectDto>> {
        let body = {
            "newName": newName
        }

        return await this.backendService.post<ProjectDto>(`projects/${projectId}/rename`, body);
    }
}