namespace SchoolApi.Common;

public sealed record ServiceError(ServiceErrorType Type, string Message);
