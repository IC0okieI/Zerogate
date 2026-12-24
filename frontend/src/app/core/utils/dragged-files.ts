export function hasDraggedFiles(event: DragEvent): boolean {
  const types = event.dataTransfer?.types;
  return !!types && Array.from(types).includes('Files');
}

export function getDroppedFiles(event: DragEvent): File[] {
  const dataTransfer = event.dataTransfer;
  if (!dataTransfer) {
    return [];
  }

  const items = Array.from(dataTransfer.items ?? []);
  if (items.length > 0) {
    const files: File[] = [];

    for (const item of items) {
      if (item.kind !== 'file') {
        continue;
      }

      const entry =
        typeof item.webkitGetAsEntry === 'function' ? item.webkitGetAsEntry() : null;

      // Folders are not supported. Skip them.
      if (entry?.isDirectory) {
        continue;
      }

      const file = item.getAsFile();
      if (file) {
        files.push(file);
      }
    }

    return files;
  }

  return Array.from(dataTransfer.files ?? []);
}
