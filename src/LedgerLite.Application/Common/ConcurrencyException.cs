using System;
using System.Collections.Generic;
using System.Text;

namespace LedgerLite.Application.Common
{
    public class ConcurrencyException(string message, Exception inner) : Exception(message, inner);
}

