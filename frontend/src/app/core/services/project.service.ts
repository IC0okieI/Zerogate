import { inject, Injectable } from '@angular/core';
import { BackendService } from './backend.service';
import { BackendResult } from '../models/backendResult';
import { ProjectDto } from '../models/project';
import { CanCreateProjectsResponse } from '../models/role';

const SELECTED_PROJECT_KEY = 'zerogate.selectedProjectId';

@Injectable({
  providedIn: 'root',
})
export class ProjectService {
  private backendService = inject(BackendService);

  currentSelectedProject: ProjectDto | null = null;

  setSelectedProject(project: ProjectDto | null): void {
    this.currentSelectedProject = project;

    if (project) {
      localStorage.setItem(SELECTED_PROJECT_KEY, project.id);
    } else {
      localStorage.removeItem(SELECTED_PROJECT_KEY);
    }
  }

  async restoreSelectedProject(): Promise<void> {
    const savedProjectId = localStorage.getItem(SELECTED_PROJECT_KEY);
    if (!savedProjectId || this.currentSelectedProject?.id === savedProjectId) {
      return;
    }

    const result = await this.getProjects();
    if (!result.success || !result.data) {
      return;
    }

    const project = result.data.find((item) => item.id === savedProjectId) ?? null;
    if (!project) {
      this.setSelectedProject(null);
      return;
    }

    this.currentSelectedProject = project;
  }

  async getProjects(): Promise<BackendResult<ProjectDto[]>> {
    return await this.backendService.get<ProjectDto[]>('projects');
  }

  async createProject(name: string, nameOnDisk: string): Promise<BackendResult<ProjectDto>> {
    let body = {
      name: name,
      nameOnDisk: nameOnDisk,
    };

    return await this.backendService.post<ProjectDto>('projects', body);
  }

  async createProjectRoleScoped(
    name: string,
    nameOnDisk: string,
    roleId: string,
  ): Promise<BackendResult<ProjectDto>> {
    let body = {
      name: name,
      nameOnDisk: nameOnDisk,
      roleId: roleId,
    };

    return await this.backendService.post<ProjectDto>('projects/role-scoped', body);
  }

  async canCreateProjects(): Promise<BackendResult<CanCreateProjectsResponse>> {
    return await this.backendService.get<CanCreateProjectsResponse>('projects/permissions/create');
  }

  async canEditProject(projectId: string): Promise<BackendResult<boolean>> {
    return await this.backendService.get<boolean>(`projects/permissions/edit/${projectId}`);
  }

  async canRescanProject(projectId: string): Promise<BackendResult<boolean>> {
    return await this.backendService.get<boolean>(`projects/permissions/rescan/${projectId}`);
  }

  async rescanProject(projectId: string): Promise<BackendResult<unknown>> {
    return await this.backendService.post<unknown>(`projects/${projectId}/rescan`, {});
  }

  async changeProjectName(projectId: string, newName: string): Promise<BackendResult<ProjectDto>> {
    let body = {
      newName: newName,
    };

    return await this.backendService.post<ProjectDto>(`projects/${projectId}/rename`, body);
  }
}
