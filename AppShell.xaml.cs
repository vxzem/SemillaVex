using System;
using Microsoft.Maui.Controls;

namespace SampleAppV2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register modal route
            Routing.RegisterRoute(nameof(CreatePostModal), typeof(CreatePostModal));
            Routing.RegisterRoute(nameof(PostDetailModal), typeof(PostDetailModal));
        }
    }
}