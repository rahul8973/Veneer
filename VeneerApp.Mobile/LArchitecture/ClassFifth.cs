
<? xml version = "1.0" encoding = "utf-8" ?>
< pages : BaseContentPage xmlns = "http://schemas.microsoft.com/dotnet/2021/maui"
                       xmlns: x = "http://schemas.microsoft.com/winfx/2009/xaml"
                       x: Class = "Linde.LIMA_NG.MAUI.Views.TripDelivery.TripSchedulePage"
                       xmlns: pages = "clr-namespace:Linde.LIMA_NG.MAUI.Views"
                       xmlns: controls = "clr-namespace:Linde.LIMA_NG.MAUI.CustomControls"
                       xmlns: resx = "clr-namespace:Linde.LIMA_NG.MAUI.Resources.Strings"
                       xmlns: converters = "clr-namespace:Linde.LIMA_NG.MAUI.Converters"
                       xmlns: utility = "clr-namespace:Linde.LIMA_NG.MAUI.Utilities"
                       xmlns: system = "clr-namespace:System;assembly=netstandard"
                       xmlns: vm = "clr-namespace:Linde.LIMA_NG.MAUI.ViewModels.TripDelivery"
                       x: TypeArguments = "vm:TripSchedulePageViewModel"
                       BackgroundColor = "White"
                       Title = "TripSchedulePage" >
    < ContentPage.Resources >
        < ResourceDictionary >
            < converters:InverseBoolConverter x:Key = "inverseboolconverter" />
            < converters:StringToSpaceConverter x:Key = "stringtospaceconverter" />
            < converters:BoolToStringConverter x:Key = "booltostringconverter" />
            < converters:BoolToColorConverter x:Key = "booltocolorconverter" />
        </ ResourceDictionary >
        < Style TargetType = "Grid" >
            < Setter Property = "VisualStateManager.VisualStateGroups" >
                < VisualStateGroupList >
                    < VisualStateGroup x: Name = "CommonStates" >
                        < VisualState x: Name = "Normal" />
                        < VisualState x: Name = "Selected" >
                            < VisualState.Setters >
                                < Setter Property = "BackgroundColor"
                                        Value = "LightBlue" />
                            </ VisualState.Setters >
                        </ VisualState >
                    </ VisualStateGroup >
                </ VisualStateGroupList >
            </ Setter >
        </ Style >
    </ ContentPage.Resources >
    < Grid RowDefinitions = "Auto,*,Auto" >
        < controls:CustomNavigationBar HeaderText = "{x:Static resx:AppResources.stTitle}" />
        < HorizontalStackLayout HorizontalOptions="End"
                               Spacing="0"
                               VerticalOptions="Center">
            <ImageButton Source="ic_printer.png"
                         IsVisible="{Binding IsBtnPrintEnabled}"
                         MaximumHeightRequest="28"
                         Margin="0,7,-10,0"
                         Command="{Binding PrintClickedCommand}"/>

            <ImageButton Source="icon_cancel"
                         IsVisible="{Binding IsIconCancelVisible}"
                         MaximumHeightRequest="26"
                         Margin="0,7,-10,0"
                         Command="{Binding CancelTripCommand}">
                <ImageButton.Triggers>
                    <DataTrigger TargetType="ImageButton"
                                 Binding="{Binding IsBtnCancelEnabled}"
                                 Value="False">
                        <Setter Property="Source"
                                Value="ic_reset.png"/>
                    </DataTrigger>
                </ImageButton.Triggers>
            </ImageButton>

            <ImageButton Source="icon_upload"
                         MaximumHeightRequest="25"
                         Command="{Binding UploadTripCommand}"/>
        </HorizontalStackLayout>
        <Grid Grid.Row="1"
              RowDefinitions="Auto,*">
            <Grid ColumnDefinitions="*,*"
                  HeightRequest="35"
                  Margin="5,0">
                <Label TextColor="Black"
                       VerticalOptions="Center"
                       FontSize="16"
                       Text="{Binding TotalDeliveriesCount}"/>

                <Label TextColor="Black"
                       VerticalOptions="Center"
                       HorizontalOptions="End"
                       FontSize="16"
                       Grid.Column="1"
                       Text="{Binding TripNumber}"/>
            </Grid>
            <CollectionView ItemsSource="{Binding DeliveryData}"
                            Grid.Row="1"
                            x:Name = "deleviriesCollectionView" >
                < CollectionView.HeaderTemplate >
                    < DataTemplate >
                        < Grid ColumnDefinitions = "5*,2.5*,2.5*"
                              HeightRequest = "40"
                              BackgroundColor = "{x:StaticResource PrimaryButtonColor}" >
                            < Label Text = "{x:Static resx:AppResources.CustomerName}"
                                   Margin = "30,0,0,0"
                                   TextColor = "White"
                                   FontSize = "15"
                                   VerticalOptions = "Center" />
                            < Label Text = "{x:Static resx:AppResources.lblDeliveryNo}"
                                   Grid.Column = "1"
                                   TextColor = "White"
                                   FontSize = "15"
                                   VerticalOptions = "Center" />

                            < Label Text = "{x:Static resx:AppResources.Status}"
                                   Margin = "0,0,20,0"
                                   Grid.Column = "2"
                                   TextColor = "White"
                                   FontSize = "15"
                                   HorizontalOptions = "End"
                                   VerticalOptions = "Center" />
                        </ Grid >
                    </ DataTemplate >
                </ CollectionView.HeaderTemplate >
                < CollectionView.ItemTemplate >
                    < DataTemplate >
                        < Grid ColumnDefinitions = "5*,2.5*,2.5*"
                              BackgroundColor = "{Binding IsSelected,Converter={x:StaticResource booltocolorconverter},ConverterParameter={x:Static utility:Constants.LISTSELECTION_CODE}}"
                              Padding = "0,0,0,-1"
                              HeightRequest = "86"
                              ColumnSpacing = "6" >
                            < Grid Margin = "5,10,0,0"
                                  ColumnDefinitions = "30,*"
                                  Grid.Column = "0" >
                                < ImageButton Source = "icon_info.png"
                                             Margin = "0,10,0,0"
                                             VerticalOptions = "Start"
                                             Command = "{Binding Source={x:Reference deleviriesCollectionView},Path=BindingContext.MaterialsInfoCommand}"
                                             CommandParameter = "{Binding .}"
                                             MaximumHeightRequest = "25" />
                                < VerticalStackLayout Grid.Column = "1" >
                                    < Label TextColor = "Black"
                                           Text = "{Binding Name}"
                                           LineBreakMode = "TailTruncation"
                                           FontSize = "15"
                                           FontAttributes = "Bold" />
                                    < Label TextColor = "Gray"
                                           FontSize = "13"
                                           MaxLines = "1"
                                           Text = "{Binding AddressLine1}"
                                           LineBreakMode = "TailTruncation"
                                           FontAttributes = "Bold" />
                                    < Label TextColor = "Gray"
                                           FontSize = "13"
                                           MaxLines = "1"
                                           LineBreakMode = "TailTruncation"
                                           Text = "{Binding Pincode}"
                                           FontAttributes = "Bold" />

                                    < VerticalStackLayout.GestureRecognizers >
                                        < TapGestureRecognizer Command = "{Binding Source={x:Reference deleviriesCollectionView},Path=BindingContext.CustomerDetailsCommand}"
                                                              CommandParameter = "{Binding .}" />
                                    </ VerticalStackLayout.GestureRecognizers >
                                </ VerticalStackLayout >
                            </ Grid >

                            < VerticalStackLayout Grid.Column = "1"
                                                 Margin = "0,15,0,0" >
                                < Label TextColor = "Black"
                                       Text = "{Binding DeliveryNo}"
                                       FontSize = "14"
                                       Margin = "5,0,0,0"
                                       FontAttributes = "None"
                                       VerticalOptions = "Center" />
                                < Label TextColor = "Gray"
                                       LineBreakMode = "TailTruncation"
                                       Text = "{Binding PhoneNo}"
                                       FontSize = "13"
                                       Margin = "5,0,0,0"
                                       FontAttributes = "None"
                                       VerticalOptions = "Center" />
                            </ VerticalStackLayout >

                            < Grid ColumnDefinitions = "*,*,*"
                                  Grid.Column = "2" >
                                < Image Source = "icon_memo"
                                       HeightRequest = "15"
                                       WidthRequest = "15"
                                       VerticalOptions = "Center"
                                       HorizontalOptions = "Center"
                                       IsVisible = "{Binding Memo}" />

                                < Image Source = "icon_flag.png"
                                       Grid.Column = "1"
                                       HeightRequest = "15"
                                       WidthRequest = "15"
                                       VerticalOptions = "Center"
                                       HorizontalOptions = "Center"
                                       IsVisible = "{Binding isSplcInstrc}" />

                                < Label Text = "{Binding Status}"
                                       TextColor = "Black"
                                       FontSize = "16"
                                       Grid.Column = "2"
                                       FontAttributes = "Bold"
                                       HorizontalOptions = "Center"
                                       VerticalOptions = "Center" />
                            </ Grid >
                            < Border Stroke = "Transparent"
                                    Grid.ColumnSpan = "3"
                                    VerticalOptions = "End"
                                    StrokeShape = "Rectangle 0"
                                    HeightRequest = "8" >
                                < Border.Background >
                                    < LinearGradientBrush EndPoint = "0,1" >
                                        < GradientStop Color = "#E7E7E7"
                                                        Offset = "0.1" />
                                        < GradientStop Color = "White"
                                                        Offset = "1" />
                                    </ LinearGradientBrush >
                                </ Border.Background >
                            </ Border >
                            < Grid.GestureRecognizers >
                                < TapGestureRecognizer Command = "{Binding Source={x:Reference deleviriesCollectionView},Path=BindingContext.DeliverySelctionCommand}"
                                                      CommandParameter = "{Binding .}" />
                            </ Grid.GestureRecognizers >
                        </ Grid >
                    </ DataTemplate >
                </ CollectionView.ItemTemplate >
            </ CollectionView >
        </ Grid >
        < Button Margin = "10"
                IsEnabled = "{Binding IsDeliveryBtnEnabled}"
                IsVisible = "{Binding IsFinaliseEnabled,Converter={x:StaticResource inverseboolconverter}}"
                Grid.Row = "2"
                Text = "{Binding IsFinaliseEnabled,Converter={x:StaticResource booltostringconverter},ConverterParameter={x:Static utility:Constants.DELIVERYTEXT_CODE}}"
                Command = "{Binding StartDeliveryCommand}"
                Style = "{x:StaticResource PrimaryButtonStyle}" />
        < Button Margin = "20"
                IsVisible = "{Binding IsFinaliseEnabled}"
                Grid.Row = "2"
                Text = "{x:Static resx:AppResources.FinalizeTripbtn}"
                Command = "{Binding FinalizeTripCommand}"
                Style = "{x:StaticResource PrimaryButtonStyle}" />


    </ Grid >
</ pages:BaseContentPage >