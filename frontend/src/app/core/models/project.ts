export class ProjectDto {
    public id: string;
    public name: string;
    public nameOnDisk: string;

    constructor(id: string, name: string, nameOnDisk: string) {
        this.id = id;
        this.name = name;
        this.nameOnDisk = nameOnDisk;
    }
}