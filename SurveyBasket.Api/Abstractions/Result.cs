namespace SurveyBasket.Api.Abstractions;

public class Result
{
    public bool IsSuccess { get; }

    public bool ISFailure => !IsSuccess;

    public Error Error { get; } = default!;

    public Result(bool _isSuccess, Error _error)
    {
        if((_isSuccess && _error != Error.None) || (!_isSuccess && _error == Error.None))
        {
            throw new InvalidOperationException("Invalid result state");
        }

        IsSuccess = _isSuccess;
        Error = _error;
    }
    public static Result Success() => new(true, Error.None);

    public static Result Failure(Error error) => new(false, error);

    public static Result<T> Success<T>(T value) => new(true, Error.None, value);
    public static Result<T> Failure<T>(Error error) => new(false, error, default);
}


public class Result<T> : Result
{
    private readonly T? _value;
    public Result(bool _isSuccess, Error _error, T? _value) : base(_isSuccess, _error)
    {
        if(_isSuccess && _value == null)
        {
            throw new InvalidOperationException("Successful result must have a value");
        }
        this._value = _value;
    }

    public T Value
    {
        get
        {
            if (ISFailure)
            {
                throw new InvalidOperationException("Cannot access value of a failed result");
            }
            return _value!;
        }
    }


}
