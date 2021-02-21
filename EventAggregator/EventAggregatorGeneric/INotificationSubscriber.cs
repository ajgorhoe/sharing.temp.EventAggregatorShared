// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Text;

namespace IG.Lib.Events
{
    public interface INotificationSubscriber<TSender, TEventArgs>
        where TSender: class
    {

        void HandleNotification(TSender sender, TEventArgs eventArgs);

    }

    public interface INotificationSubscriber<TEventArgs> : INotificationSubscriber<object, TEventArgs>
    {  }


}
