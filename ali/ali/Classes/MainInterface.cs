using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace ali
{
    public interface MainInterface
    {
        /// <summary>
        /// هذه الدلة تعيد كل السجلات
        /// </summary>
        DataTable Alldata();

        /// <summary>
        /// هذه الدالة تعيد أكبر رقم في المفتاح الرئيسي
        /// </summary>
        int MaxNo();
    }
}
