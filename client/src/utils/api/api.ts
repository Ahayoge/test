type ApiRequestConfig = import('axios').AxiosRequestConfig;

export type RequestConfig<Params = undefined> = Params extends undefined
  ? { config?: ApiRequestConfig }
  : { params: Params; config?: ApiRequestConfig };

export interface MutationSettings<Params = void, Func = any> {
  config?: ApiRequestConfig;
  options?: import('@tanstack/react-query').UseMutationOptions<
    Awaited<ReturnType<Func>>,
    any,
    Params,
    any
  >;
}

export interface QuerySettings<Func = any> {
  config?: ApiRequestConfig;
  options?: Omit<
    import('@tanstack/react-query').UseQueryOptions<
      Awaited<ReturnType<Func>>,
      any,
      Awaited<ReturnType<Func>>,
      any
    >,
    'queryKey'
  >;
}

export interface InfinityQuerySettings<
  Data = unknown,
  Error = unknown,
  Params extends readonly unknown[] = readonly unknown[],
  TQueryKey extends readonly unknown[] = readonly unknown[]
> {
  config?: ApiRequestConfig;
  options?: import('@tanstack/react-query').UseInfiniteQueryOptions<
    Data,
    Error,
    Data,
    Params,
    TQueryKey
  >;
}
