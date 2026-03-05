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
        => Success(data, message);

    /// <summary>
    /// Creates a failure result by propagating a failed Result.
    /// </summary>
    /// <param name="failedResult">The failed result to propagate</param>
    /// <returns>A failure Result with the same message and error code</returns>
    protected Result<T> Failure<T>(Result failedResult)
        => Result<T>.Failure(failedResult.Message, failedResult.ErrorCode);

    /// <summary>
    /// Creates a failure result by propagating a failed generic Result.
    /// </summary>
    /// <typeparam name="T">The type of the failed result</typeparam>
    /// <param name="failedResult">The failed result to propagate</param>
    /// <returns>A failure Result with the same message and error code</returns>
    protected Result<TOutput> Failure<TInput, TOutput>(Result<TInput> failedResult)
        => Result<TOutput>.Failure(failedResult.Message, failedResult.ErrorCode);


    /// <summary>
    /// Converts a failed generic type Result into a failed non-generic Result.
    /// </summary>
    /// <typeparam name="T">The type of the failed result</typeparam>
    /// <param name="failedResult">The failed result to propagate</param>
    /// <returns>A failure Result with the same message and error code</returns>
    protected Result Failure<T>(Result<T> failedResult)
       => Result.Failure(failedResult.Message, failedResult.ErrorCode);


}
