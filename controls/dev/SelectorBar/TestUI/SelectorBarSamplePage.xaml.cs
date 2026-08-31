// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using MUXControlsTestApp.Samples.Model;
using System;
using System.Collections.ObjectModel;

namespace MUXControlsTestApp
{
    public sealed partial class SelectorBarSamplePage : TestPage
    {
        private ObservableCollection<Recipe> _colRemotePhotos = null;
        private ObservableCollection<Recipe> _colSharedPhotos = null;
        private ObservableCollection<Recipe> _colFavoritePhotos = null;
        private bool _isVisualStateTrackingHookedUp = false;

        public SelectorBarSamplePage()
        {
            this.InitializeComponent();
            this.Loaded += SelectorBarSamplePage_Loaded;

            _colRemotePhotos = new ObservableCollection<Recipe>();
            _colSharedPhotos = new ObservableCollection<Recipe>();
            _colFavoritePhotos = new ObservableCollection<Recipe>();

            int imageCount = 20;

            for (int itemIndex = 0; itemIndex < imageCount; itemIndex++)
            {
                _colRemotePhotos.Add(new Recipe()
                {
                    ImageUri = new Uri(string.Format("ms-appx:///Images/vette{0}.jpg", itemIndex % 126 + 1))
                });
                _colSharedPhotos.Add(new Recipe()
                {
                    ImageUri = new Uri(string.Format("ms-appx:///Images/vette{0}.jpg", itemIndex % 126 + imageCount + 1))
                });
                _colFavoritePhotos.Add(new Recipe()
                {
                    ImageUri = new Uri(string.Format("ms-appx:///Images/vette{0}.jpg", itemIndex % 126 + 2 * imageCount + 1))
                });
            }
        }

        ~SelectorBarSamplePage()
        {
        }

        private void SelectorBarSamplePage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!HookupVisualStateTracking())
            {
                // The SelectorBarItems are realized by the ItemsView inside the SelectorBar's template, so
                // selectorBarItemShared may not be templated yet when the page is loaded. LayoutUpdated is
                // used for the retry rather than selectorBarItemShared.Loaded because that Loaded may already
                // have been raised by the time this handler runs, in which case it would never fire again.
                this.LayoutUpdated += SelectorBarSamplePage_LayoutUpdated;
            }
        }

        private void SelectorBarSamplePage_LayoutUpdated(object sender, object e)
        {
            if (HookupVisualStateTracking())
            {
                this.LayoutUpdated -= SelectorBarSamplePage_LayoutUpdated;
            }
        }

        // Surfaces selectorBarItemShared's current 'CombinedStates' visual state name through a UIA-readable
        // TextBlock so interaction tests can verify visual state transitions on a SelectorBarItem.
        private bool HookupVisualStateTracking()
        {
            if (_isVisualStateTrackingHookedUp)
            {
                return true;
            }

            if (VisualTreeHelper.GetChildrenCount(selectorBarItemShared) == 0)
            {
                return false;
            }

            if (VisualTreeHelper.GetChild(selectorBarItemShared, 0) is FrameworkElement templateRoot)
            {
                foreach (VisualStateGroup group in VisualStateManager.GetVisualStateGroups(templateRoot))
                {
                    if (group.Name == "CombinedStates")
                    {
                        group.CurrentStateChanged += (s, args) =>
                        {
                            CurrentVisualStateTextBlock.Text = args.NewState?.Name ?? string.Empty;
                        };

                        if (group.CurrentState != null)
                        {
                            CurrentVisualStateTextBlock.Text = group.CurrentState.Name;
                        }

                        _isVisualStateTrackingHookedUp = true;

                        return true;
                    }
                }
            }

            return false;
        }

        private void SelectorBar_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
        {
            if (sender.SelectedItem == selectorBarItemRemote)
            {
                photos.ItemsSource = _colRemotePhotos;
            }
            else if (sender.SelectedItem == selectorBarItemShared)
            {
                photos.ItemsSource = _colSharedPhotos;
            }
            else
            {
                photos.ItemsSource = _colFavoritePhotos;
            }

            if (tblSelectedSelectorBarItem != null)
            {
                tblSelectedSelectorBarItem.Text = sender.SelectedItem == null ? "null" : sender.SelectedItem.Name;
            }
        }
    }
}
