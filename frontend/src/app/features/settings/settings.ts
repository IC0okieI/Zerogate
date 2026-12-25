import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AppHeader } from '../../shared/components/header/header';
import { ProjectService } from '../../core/services/project.service';
import { ProjectDto } from '../../core/models/project';
import { RoleDto } from '../../core/models/role';

@Component({
  selector: 'settings-component',
  imports: [FormsModule, AppHeader],
  templateUrl: './settings.html',
  styleUrl: './settings.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SettingsComponent implements OnInit {
  private readonly projectService = inject(ProjectService);

  readonly projects = signal<ProjectDto[]>([]);
  readonly selectedProjectId = signal('');
  readonly currentProject = computed(
    () => this.projects().find((project) => project.id === this.selectedProjectId()) ?? null,
  );

  readonly isLoading = signal(true);
  readonly loadError = signal<string | null>(null);
  readonly canCreateProjectsGlobally = signal(false);
  readonly createRoles = signal<RoleDto[]>([]);
  readonly canCreateProjects = computed(
    () => this.canCreateProjectsGlobally() || this.createRoles().length > 0,
  );
  readonly canEditCurrentProject = signal(false);
  readonly canRescanCurrentProject = signal(false);

  readonly isRescanning = signal(false);
  readonly rescanError = signal<string | null>(null);
  readonly rescanMessage = signal<string | null>(null);

  readonly showCreateForm = signal(false);
  readonly isCreating = signal(false);
  readonly createError = signal<string | null>(null);
  createName = '';
  createNameOnDisk = '';
  createRoleId = '';

  readonly showEditForm = signal(false);
  readonly isSaving = signal(false);
  readonly editError = signal<string | null>(null);
  editName = '';

  ngOnInit(): void {
    void this.loadProjects();
  }

  onProjectSelected(projectId: string): void {
    void this.selectProject(projectId);
  }

  openCreateForm(): void {
    this.createName = '';
    this.createNameOnDisk = '';
    this.createRoleId = this.canCreateProjectsGlobally()
      ? ''
      : (this.createRoles()[0]?.id ?? '');
    this.createError.set(null);
    this.showEditForm.set(false);
    this.showCreateForm.set(true);
  }

  cancelCreate(): void {
    this.showCreateForm.set(false);
    this.createError.set(null);
  }

  async createProject(event: Event): Promise<void> {
    event.preventDefault();

    if (this.isCreating()) {
      return;
    }

    const name = this.createName.trim();
    const nameOnDisk = this.createNameOnDisk.trim();

    if (!name || !nameOnDisk) {
      this.createError.set('Name and name on disk are required.');
      return;
    }

    const roleId = this.createRoleId;
    if (!roleId && !this.canCreateProjectsGlobally()) {
      this.createError.set('A role is required.');
      return;
    }

    this.isCreating.set(true);
    this.createError.set(null);

    const result = roleId
      ? await this.projectService.createProjectRoleScoped(name, nameOnDisk, roleId)
      : await this.projectService.createProject(name, nameOnDisk);
    this.isCreating.set(false);

    const created = result.data;
    if (!result.success || !created) {
      this.createError.set(result.error ?? 'Could not create the project.');
      return;
    }

    this.projects.update((projects) => [...projects, created]);
    this.showCreateForm.set(false);
    this.createName = '';
    this.createNameOnDisk = '';
    this.createRoleId = '';
    void this.selectProject(created.id);
  }

  openEditForm(): void {
    const project = this.currentProject();

    if (!project) {
      return;
    }

    this.editName = project.name;
    this.editError.set(null);
    this.showCreateForm.set(false);
    this.showEditForm.set(true);
  }

  cancelEdit(): void {
    this.showEditForm.set(false);
    this.editError.set(null);
  }

  async saveProjectName(event: Event): Promise<void> {
    event.preventDefault();

    if (this.isSaving()) {
      return;
    }

    const project = this.currentProject();
    if (!project) {
      return;
    }

    const newName = this.editName.trim();
    if (!newName) {
      this.editError.set('Project name is required.');
      return;
    }

    this.isSaving.set(true);
    this.editError.set(null);

    const result = await this.projectService.changeProjectName(project.id, newName);
    this.isSaving.set(false);

    const updated = result.data;
    if (!result.success || !updated) {
      this.editError.set(result.error ?? 'Could not update the project name.');
      return;
    }

    this.projects.update((projects) =>
      projects.map((item) => (item.id === updated.id ? updated : item)),
    );
    this.projectService.setSelectedProject(updated);
    this.showEditForm.set(false);
  }

  private async loadProjects(): Promise<void> {
    this.isLoading.set(true);
    this.loadError.set(null);

    const [projectsResult, createPermission] = await Promise.all([
      this.projectService.getProjects(),
      this.projectService.canCreateProjects(),
    ]);

    const createPermissionData = createPermission.success ? createPermission.data : null;
    this.canCreateProjectsGlobally.set(createPermissionData?.global === true);
    this.createRoles.set(createPermissionData?.rolesWithCreateProjectsPermission ?? []);

    const projects = projectsResult.data;
    if (!projectsResult.success || !projects) {
      this.loadError.set(projectsResult.error ?? 'Could not load projects.');
      this.isLoading.set(false);
      return;
    }

    this.projects.set(projects);

    const previouslySelected = this.projectService.currentSelectedProject;
    const initialProject =
      projects.find((project) => project.id === previouslySelected?.id) ?? null;

    if (initialProject) {
      await this.selectProject(initialProject.id);
    } else {
      this.selectedProjectId.set('');
      this.projectService.setSelectedProject(null);
      this.canEditCurrentProject.set(false);
      this.canRescanCurrentProject.set(false);
    }

    this.isLoading.set(false);
  }

  private async selectProject(projectId: string): Promise<void> {
    this.selectedProjectId.set(projectId);

    const project = this.projects().find((item) => item.id === projectId) ?? null;
    this.projectService.setSelectedProject(project);
    this.canEditCurrentProject.set(false);
    this.canRescanCurrentProject.set(false);
    this.rescanError.set(null);
    this.rescanMessage.set(null);

    if (!project) {
      if (projectId) {
        console.warn(`Selected project with ID ${projectId} not found.`);
      }

      return;
    }

    const [editPermission, rescanPermission] = await Promise.all([
      this.projectService.canEditProject(project.id),
      this.projectService.canRescanProject(project.id),
    ]);

    if (this.selectedProjectId() === project.id) {
      this.canEditCurrentProject.set(editPermission.success && editPermission.data === true);
      this.canRescanCurrentProject.set(
        rescanPermission.success && rescanPermission.data === true,
      );
    }
  }

  async rescanProject(): Promise<void> {
    if (this.isRescanning()) {
      return;
    }

    const project = this.currentProject();
    if (!project) {
      return;
    }

    this.isRescanning.set(true);
    this.rescanError.set(null);
    this.rescanMessage.set(null);

    const result = await this.projectService.rescanProject(project.id);
    this.isRescanning.set(false);

    if (!result.success) {
      this.rescanError.set(result.error ?? 'Could not rescan the project.');
      return;
    }

    this.rescanMessage.set('Project rescanned.');
  }
}
