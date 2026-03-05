export interface ApiResponse<T> {
  statusCode: number;
  code: string;
  datas?: T;
  errors?: Record<string, string>;
}
