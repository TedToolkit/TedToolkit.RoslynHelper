// -----------------------------------------------------------------------
// <copyright file="IStatementOwner.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// The owner of the statements.
/// </summary>
public interface IStatementOwner
{
    /// <summary>
    /// Gets the members.
    /// </summary>
    List<IStatement> Statements { get; }
}