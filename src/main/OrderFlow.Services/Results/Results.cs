namespace OrderFlow.Services.Results; 

public sealed record Result<TValue, TError>(TValue Value, IReadOnlyList<TError> Errors) {
    public bool IsSuccess => Errors.Count == 0;
    public bool IsFaulted => !this.IsSuccess;

    public static Result<TValue, TError> Success(TValue value, IReadOnlyList<TError> errors) {
        return new Result<TValue, TError>(value, errors);
    }
}