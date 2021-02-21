// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Text;

namespace IG.Lib.Events
{




    public interface IEventAggregatorGeneric
    {

        void PublishNotification<TSender, TEventArgs, TFilterData>(TSender sender, TEventArgs eventArgs, TFilterData filterInfo)
            where TSender: class where TFilterData: class;

        INotificationSubscription<TSender, TEventArgs, TFilterData> SubscribeToNotifications<TSender, TEventArgs, TFilterData>()
            where TSender: class where TFilterData : class;



    }

}
