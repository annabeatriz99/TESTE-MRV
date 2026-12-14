type ProblemDetails = {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  readonly fieldErrors: Record<string, string[]>

  constructor(message: string, fieldErrors: Record<string, string[]> = {}) {
    super(message)
    this.name = 'ApiError'
    this.fieldErrors = fieldErrors
  }
}

export async function getJson<T>(path: string): Promise<T> {
  const response = await send(path)
  return (await response.json()) as T
}

export async function post(path: string): Promise<void> {
  await send(path, { method: 'POST' })
}

export async function postJson<T>(path: string, body: unknown): Promise<T> {
  const response = await send(path, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
  return (await response.json()) as T
}

async function send(path: string, init?: RequestInit): Promise<Response> {
  const response = await fetch(path, init)

  if (!response.ok) {
    throw await toApiError(response)
  }

  return response
}

async function toApiError(response: Response): Promise<ApiError> {
  try {
    const problem = (await response.json()) as ProblemDetails
    return new ApiError(problem.detail ?? problem.title ?? response.statusText, problem.errors)
  } catch {
    return new ApiError(response.statusText || 'Unexpected error, please try again.')
  }
}
