export const extractAuthErrorMessage = (error: unknown) => {
  const apiError = error as {
    data?: { errors?: Record<string, string | string[]>; code?: string; message?: string; title?: string };
    error?: string;
  };

  const errors = apiError?.data?.errors;
  if (errors) {
    const firstEntry = Object.values(errors)[0];
    if (Array.isArray(firstEntry)) {
      return firstEntry[0];
    }
    if (firstEntry) {
      return firstEntry;
    }
  }

  return apiError?.data?.message || apiError?.data?.title || apiError?.error || 'Islem basarisiz oldu.';
};
