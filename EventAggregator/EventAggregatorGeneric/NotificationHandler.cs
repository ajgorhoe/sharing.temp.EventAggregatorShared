// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IG.Lib.Events
{
    public delegate void NotificationHandler<TSender, TEventArgs>(TSender sender, TEventArgs eventArgs)
        where TSender : class;

    public delegate void NotificationHandler<TEventArgs>(object sender, TEventArgs eventArgs);

}
