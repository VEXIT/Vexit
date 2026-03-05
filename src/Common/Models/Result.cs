/*************************************************************
 *
 *  Copyright    : © VEXIT 2025, www.vexit.com
 *  Author       : Vex Tatarevic
 *  Date Created : 2011-07-23 - Initially created as Model used for returning transaction result or api result
 *  Date Updated : 2025-10-31 | Vex | Changed from  from class to `readonly record struct` for performance and immutability
 *
 *************************************************************/

namespace Vexit.Common.Models;

/// <summary>
/// Result type optimized for CLI operations. <br/>
/// Uses readonly record struct for performance and immutability.
/// </summary>
/// <typeparam name="T">The type of data returned on success</typeparam>
public readonly record struct Result<T> : IIResult<T>
{
    private Result(bool isSuccess, T? data, string? message, string? errorCode, Exception? exception = null)
    {
        IsSuccess = isSuccess;
        Data = data;
        Message = message;
        ErrorCode = errorCode;
        Exception = exception;
    }

    /// <summary>
    /// Indicates if the operation was successful
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Indicates if the operation failed (any failure, including errors)
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Indicates if the operation failed due to a system error (exception)
    /// </summary>
    public bool IsError => Exception != null;


    /// <summary>
    /// Whether the result has message to print
    /// </summary>
    public bool HasMessage => !string.IsNullOrEmpty(Message);

    /// <summary>
    /// The data returned when the operation is successful
    /// </summary>
    public T? Data { get; }

    /// <summary>
    /// Optional message describing the result (success or error)
    /// </summary>
    public string? Message { get; }

    /// <summary>
    /// Optional error code for programmatic error handling
    /// </summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// The exception that caused the failure (if any)
    /// </summary>
    public Exception? Exception { get; }

    // Factory Methods for Clean Instantiation

    /// <summary>
    /// Creates a successful result with data
    /// </summary>
    public static Result<T> Success(T data, string? message = null)
        => new(true, data, message, null, null);

    /// <summary>
    /// Creates a successful result without data (for void operations)
    /// </summary>
    public static Result<T> Ok(string? message = null)
        => new(true, default, message, null, null);

    /// <summary>
    /// Creates a failure result with an error message
    /// </summary>
    public static Result<T> Failure(string? errorMessage = null, string? errorCode = null)
        => new(false, default, errorMessage, errorCode, null);

    /// <summary>
    /// Creates a failure result with an exception
    /// </summary>
    public static Result<T> Error(Exception ex, string? errorCode = null)
        => new(false, default, ex.Message, errorCode, ex);
}

/// <summary>
/// Non-generic result type for operations that don't return data.
/// Uses readonly record struct for performance and immutability.
/// </summary>
public readonly record struct Result : IIResult
{
    private Result(bool isSuccess, string? message, string? errorCode, Exception? exception = null)
    {
        IsSuccess = isSuccess;
        Message = message;
        ErrorCode = errorCode;
        Exception = exception;
    }

    /// <summary>
    /// Indicates if the operation was successful
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Indicates if the operation failed (any failure, including errors)
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Indicates if the operation failed due to a system error (exception)
    /// </summary>
    public bool IsError => Exception != null;

    /// <summary>
    /// Whether the result has message to print
    /// </summary>
    public bool HasMessage => !string.IsNullOrEmpty(Message);

    /// <summary>
    /// Optional message describing the result (success or error)
    /// </summary>
    public string? Message { get; }

    /// <summary>
    /// Optional error code for programmatic error handling
    /// </summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// The exception that caused the failure (if any)
    /// </summary>
    public Exception? Exception { get; }

    // Factory Methods for Clean Instantiation

    /// <summary>
    /// Creates a successful result
    /// </summary>
    public static Result Ok(string? message = null)
        => new(true, message, null, null);

    /// <summary>
    /// Creates a successful result (alias for Ok)
    /// </summary>
    public static Result Success(string? message = null)
        => Ok(message);

    /// <summary>
    /// Creates a failure result with an error message
    /// </summary>
    public static Result Failure(string? errorMessage = null, string? errorCode = null)
        => new(false, errorMessage, errorCode, null);

    /// <summary>
    /// Creates a failure result with an exception
    /// </summary>
    public static Result Error(Exception ex, string? errorCode = null)
        => new(false, ex.Message, errorCode, ex);
}
