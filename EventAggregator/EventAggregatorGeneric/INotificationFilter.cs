// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Text;

namespace IG.Lib.Events
{



    public interface INotificationFilter<TSender, TEventArgs, TFilterData>
        where TSender: class
        where TFilterData: class // , INotificationFilterData
    {

        bool Matches(TSender sender, TEventArgs EventArgs, TFilterData TFilterInfo);

    }


    public interface INotificationFilter<TEventArgs, TFilterData> : INotificationFilter<object, TEventArgs, TFilterData>
        where TFilterData: class
    {  }



}
