/*
 * MIT License
 * 
 * Copyright (c) 2025 Extreme Solutions
 * 
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 * 
 * The above copyright notice and this permission notice shall be included in all
 * copies or substantial portions of the Software.
 * 
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
 * SOFTWARE.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace esMT940.Classes
{
    [Serializable]
    public class Stmt
    {
        public string StmtSequence { get; set; } = string.Empty;
        public string StmtReference { get; set; } = string.Empty;
        public string StmtAccount { get; set; } = string.Empty;
        public string StmtCurrency { get; set; } = string.Empty;
        public double StmtOpeningBalance { get; set; }
        public double StmtClosingBalance { get; set; }
        public ICollection<Transaction>? StmtTransactions { get; set; }

        public Stmt() 
        { 
            StmtTransactions = new List<Transaction>();
        }

        public Stmt(Stmt stmt)
        {
            if (stmt == null)
            {
                throw new ArgumentNullException(nameof(stmt));
            }
            
            StmtSequence = stmt.StmtSequence;
            StmtReference = stmt.StmtReference;
            StmtAccount = stmt.StmtAccount;
            StmtCurrency = stmt.StmtCurrency;
            StmtOpeningBalance = stmt.StmtOpeningBalance;
            StmtClosingBalance = stmt.StmtClosingBalance;
            StmtTransactions = stmt.StmtTransactions;
        }
    }
}
