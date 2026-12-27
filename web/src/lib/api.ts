export class ApiError extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.status = status
  }
}

async function toApiError(response: Response): Promise<ApiError> {
  const problem = await response.json().catch(() => null)
  return new ApiError(response.status, problem?.detail ?? `Request mislukt (${response.status})`)
}

export async function apiGet<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(path, {
    signal,
    headers: { Accept: 'application/json' },
  })

  if (!response.ok) throw await toApiError(response)

  return (await response.json()) as T
}

export async function apiPost<T = void>(path: string, body?: unknown): Promise<T> {
  const hasBody = body !== undefined

  const response = await fetch(path, {
    method: 'POST',
    headers: {
      Accept: 'application/json',
      ...(hasBody ? { 'Content-Type': 'application/json' } : {}),
    },
    body: hasBody ? JSON.stringify(body) : undefined,
  })

  if (!response.ok) throw await toApiError(response)

  // 204 No Content heeft geen body
  if (response.status === 204) return undefined as T

  return (await response.json()) as T
}
