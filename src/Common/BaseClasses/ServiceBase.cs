/*************************************************************
 *
 *  Copyright    : © VEXIT 2025, www.vexit.com
 *  Author       : Vex Tatarevic
 *  Date Created : 2025-11-20 - Base class for Service implementations with helper methods
 *  Date Updated : 
 *
 *************************************************************/

using Vexit.Common.Models;

namespace Vexit.Common.BaseClasses;

/// <summary>
/// Base class for Service implementations that provides helper methods for common Result operations.
/// </summary>
public abstract class ServiceBase
{
    /// <summary>
    /// Creates a successful result with data.
    /// </summary>
    /// <param name="data">The output data</param>
    /// <param name="message">Optional success message</param>
    /// <returns>A successful Result</returns>
    protected Result<T> Success<T>(T data, string? message = null)
        => Result<T>.Success(data, message);

    /// <summary>
    /// Creates a successful result with data (alias for Success).
    /// </summary>
    /// <param name="data">The output data</param>
    /// <param name="message">Optional success message</param>
    /// <returns>A successful Result</returns>
    protected Result<T> Ok<T>(T data, string? message = null)
        => Result<T>.Success(data, message);

    /// <summary>
    /// Creates a failure result by propagating a failed Result.
    /// </summary>
    /// <param name="failedResult">The failed result to propagate</param>
    /// <returns>A failure Result with the same message and error code</returns>
    protected Result<T> Failure<T>(Result failedResult)
        => Result<T>.Failure(
            failureCode: failedResult.FailureCode ?? string.Empty,
            failureMessage: failedResult.Message ?? failedResult.FailureCode ?? string.Empty);
            

    /// <summary>
    /// Creates a failure result by propagating a failed generic Result.
    /// </summary>
    /// <typeparam name="TInput">The type of the input result</typeparam>
    /// <typeparam name="TOutput">The type of the output result</typeparam>
    /// <param name="failedResult">The failed result to propagate</param>
    /// <returns>A failure Result with the same message and failure code</returns>
    protected Result<TOutput> Failure<TInput, TOutput>(Result<TInput> failedResult)
        => Result<TOutput>.Failure(            
            failureCode: failedResult.FailureCode ?? string.Empty,
            failureMessage: failedResult.Message ?? failedResult.FailureCode ?? string.Empty);


    /// <summary>
    /// Converts a failed generic type Result into a failed non-generic Result.
    /// </summary>
    /// <typeparam name="T">The type of the failed result</typeparam>
    /// <param name="failedResult">The failed result to propagate</param>
    /// <returns>A failure Result with the same message and error code</returns>
    protected Result Failure<T>(Result<T> failedResult)
       => Result.Failure(
        failureCode: failedResult.FailureCode ?? string.Empty, 
        failureMessage: failedResult.Message ?? string.Empty);

    protected Result<T> Failure<T>(string failureCode, string? failureMessage = null)
        => Result<T>.Failure(
            failureCode: failureCode, 
            failureMessage: failureMessage ?? string.Empty);

    protected Result<T> FailWithCode<T>(string code)
        => Result<T>.FailWithCode(code);

    protected Result<T> FailWithMessage<T>(string message)
        => Result<T>.FailWithMessage(message);

    protected Result<T> Error<T>(Exception exception, string? errorCode = null)
        => Result<T>.Error(exception, errorCode);


    //------- Non-generic methods -------

    protected Result Ok(string? message = null)
        => Result.Ok(message);

    protected Result Success(string? message = null)
        => Result.Success(message);

    protected Result Failure(string failureCode, string? failureMessage = null)
        => Result.Failure(
            failureCode: failureCode, 
            failureMessage: failureMessage ?? string.Empty);

    protected Result FailWithCode(string code)
        => Result.FailWithCode(code);

    protected Result FailWithMessage(string message)
        => Result.FailWithMessage(message);

    protected Result Error(Exception exception, string? errorCode = null)
        => Result.Error(exception, errorCode);

}
