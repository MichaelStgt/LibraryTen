// <copyright file="IssueState.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    public enum IssueState
    {
        None = 0,
        New = 1,
        Open = 2,
        Waiting = 3,
        Developing = 4,
        WantFix = 5,
        Rejected = 6,
        Resolved = 7
    }
}
