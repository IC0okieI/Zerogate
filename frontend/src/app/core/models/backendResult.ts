export class BackendResult<T> {
    success: boolean;
    data?: T;
    error?: string;

    constructor(success: boolean, data?: T, error?: string) {
        this.success = success;
        this.data = data;
        this.error = error;
    }
}