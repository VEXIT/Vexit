/*************************************************************
 *
 *  Copyright    : © VEXIT 2025, www.vexit.com
 *  Author       : Vex Tatarevic
 *  Date Created : 2011-07-23 - Initially created as Model used for returning transaction result or api result
 *  Date Updated : 2025-10-31 | Vex | Changed from  from class to `readonly record struct` for performance and immutability
 *
 *************************************************************/

using System.Text.Json.Serialization;

namespace Vexit.Common.Models;

/// <summary>
/// Result type optimized for CLI operations. <br/>
/// Uses readonly record struct for performance and immutability.
/// </summary>
/// <typeparam name="T">The type of data returned on success</typeparam>
public readonly record struct Result<T> : IIResult<T>
{
    private Result(bool isSuccess, T? data, string? message, string? failureCode, Exception? exception = null)
    {
        IsSuccess = isSuccess;
        Data = data;
        Message = message;
        FailureCode = failureCode;
        Exception = exception;
    }

    /// <summary>
    /// <inheritdoc cref="IIResult.IsSuccess"/>
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// <inheritdoc cref="IIResult.IsFailure"/>
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// <inheritdoc cref="IIResult.IsError"/>
    /// </summary>
    public bool IsError => Exception != null;


    /// <summary>
    /// <inheritdoc cref="IIResult.HasMessage"/>
    /// </summary>
    public bool HasMessage => !string.IsNullOrEmpty(Message);

    public T? Data { get; }

    /// <summary>
    /// <inheritdoc cref="IIResult.Message"/>
    /// </summary>
    public string? Message { get; }

    /// <summary>
    /// <inheritdoc cref="IIResult.FailureCode"/>
    /// </summary>
    public string? FailureCode { get; }

    /// <summary>
    /// <inheritdoc cref="IIResult.Exception"/>
    /// </summary>
    [JsonIgnore]
    public Exception? Exception { get; }

    //--------------------------------------------
    // Factory Methods for Clean Instantiation
    //--------------------------------------------
    public static Result<T> Success(T data, string? message = null)
        => new(true, data, message, null, null);

    public static Result<T> Ok(string? message = null)
        => new(true, default, message, null, null);

    public static Result<T> Failure(string failureCode, string failureMessage)
        => new(false, default, failureMessage, failureCode, null);

    public static Result<T> FailWithCode(string failureCode)
        => new(false, default, null, failureCode, null);

    public static Result<T> FailWithMessage(string failureMessage)
        => new(false, default, failureMessage, null, null);

    public static Result<T> FailWithCodeAndData(string failureCode, T data)
        => new(false, data, null, failureCode, null);

    public static Result<T> Error(Exception ex, string? errorCode = null)
        => new(false, default, ex.Message, errorCode, ex);
}

/// <summary>
/// Non-generic result type for operations that don't return data.
/// Uses readonly record struct for performance and immutability.
/// </summary>
public readonly record struct Result : IIResult
{
    private Result(bool isSuccess, string? message, string? failureCode, Exception? exception = null)
    {
        IsSuccess = isSuccess;
        Message = message;
        FailureCode = failureCode;
        Exception = exception;
    }

    /// <summary>
    /// <inheritdoc cref="IIResult.IsSuccess"/>
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// <inheritdoc cref="IIResult.IsFailure"/>
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// <inheritdoc cref="IIResult.IsError"/>
    /// </summary>
    public bool IsError => Exception != null;

    /// <summary>
    /// <inheritdoc cref="IIResult.HasMessage"/>
    /// </summary>
    public bool HasMessage => !string.IsNullOrEmpty(Message);

    /// <summary>
    /// <inheritdoc cref="IIResult.Message"/>
    /// </summary>
    public string? Message { get; }

    /// <summary>
    /// <inheritdoc cref="IIResult.FailureCode"/>
    /// </summary>
    public string? FailureCode { get; }

    /// <summary>
    /// <inheritdoc cref="IIResult.Exception"/>
    /// </summary>
    [JsonIgnore]
    public Exception? Exception { get; }

    // Factory Methods for Clean Instantiation

    public static Result Ok(string? message = null)
        => new(true, message, null, null);

    public static Result Success(string? message = null)
        => Ok(message);

    public static Result Failure(string failureCode, string failureMessage)
        => new(false, failureMessage, failureCode, null);

    public static Result FailWithCode(string failureCode)
        => new(false, null, failureCode, null);

    public static Result FailWithMessage(string failureMessage)
        => new(false, failureMessage, null, null);

    public static Result Error(Exception ex, string? errorCode = null)
        => new(false, ex.Message, errorCode, ex);
}
