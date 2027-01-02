using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace AsistentePC;

// Un solo estilo para las ventanas: papel, tinta y un acento
static class Theme
{
    public static Brush Of(string hex) { var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)); b.Freeze(); return b; }
    public static readonly Brush Paper = Of("#121418"), Side = Of("#0D0F12"), Card = Of("#1A1D23"), Line = Of("#2A2F38"),
        Ink = Of("#ECEEF2"), Soft = Of("#9AA3AF"), Accent = Of("#63C5E0"), Warn = Of("#F2A071"), OnAccent = Of("#08151B");

    public static ResourceDictionary Styles() => (ResourceDictionary)XamlReader.Parse("""
        <ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
          <Style TargetType="Button">
            <Setter Property="Background" Value="#1A1D23"/><Setter Property="Foreground" Value="#ECEEF2"/>
            <Setter Property="BorderBrush" Value="#39404B"/><Setter Property="Padding" Value="14,6"/>
            <Setter Property="Margin" Value="0,0,10,10"/><Setter Property="Cursor" Value="Hand"/>
            <Setter Property="RenderTransformOrigin" Value="0.5,0.5"/><Setter Property="MinHeight" Value="36"/><Setter Property="HorizontalContentAlignment" Value="Center"/>
            <Setter Property="Template"><Setter.Value>
              <ControlTemplate TargetType="Button">
                <Grid>
                  <Border x:Name="B" CornerRadius="6" Background="{TemplateBinding Background}" BorderBrush="{TemplateBinding BorderBrush}" BorderThickness="1"/>
                  <Border x:Name="H" CornerRadius="6" Background="#ECEEF2" Opacity="0"/>
                  <ContentPresenter Margin="{TemplateBinding Padding}" HorizontalAlignment="{TemplateBinding HorizontalContentAlignment}" VerticalAlignment="Center"/>
                </Grid>
                <ControlTemplate.Triggers>
                  <Trigger Property="IsMouseOver" Value="True">
                    <Trigger.EnterActions><BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetName="H" Storyboard.TargetProperty="Opacity" To="0.07" Duration="0:0:0.14"/></Storyboard></BeginStoryboard></Trigger.EnterActions>
                    <Trigger.ExitActions><BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetName="H" Storyboard.TargetProperty="Opacity" To="0" Duration="0:0:0.22"/></Storyboard></BeginStoryboard></Trigger.ExitActions>
                  </Trigger>
                  <Trigger Property="IsKeyboardFocused" Value="True"><Setter TargetName="B" Property="BorderBrush" Value="#63C5E0"/></Trigger>
                  <Trigger Property="IsPressed" Value="True"><Setter Property="RenderTransform"><Setter.Value><ScaleTransform ScaleX="0.97" ScaleY="0.97"/></Setter.Value></Setter></Trigger>
                  <Trigger Property="IsEnabled" Value="False"><Setter Property="Opacity" Value="0.45"/></Trigger>
                </ControlTemplate.Triggers>
              </ControlTemplate>
            </Setter.Value></Setter>
          </Style>
          <Style TargetType="TextBox"><Setter Property="VerticalContentAlignment" Value="Stretch"/>
            <Setter Property="Foreground" Value="#ECEEF2"/><Setter Property="Background" Value="#1A1D23"/>
            <Setter Property="BorderBrush" Value="#39404B"/><Setter Property="Padding" Value="11,7"/>
            <Setter Property="Margin" Value="0,0,10,10"/><Setter Property="CaretBrush" Value="#63C5E0"/>
            <Setter Property="Template"><Setter.Value>
              <ControlTemplate TargetType="TextBox">
                <Border x:Name="B" CornerRadius="6" Background="{TemplateBinding Background}" BorderBrush="{TemplateBinding BorderBrush}" BorderThickness="1">
                  <Grid>
                    <TextBlock x:Name="Hint" Text="{TemplateBinding Tag}" Margin="{TemplateBinding Padding}" Foreground="#7D8693" VerticalAlignment="{TemplateBinding VerticalContentAlignment}" IsHitTestVisible="False" Visibility="Collapsed" TextWrapping="Wrap"/>
                    <ScrollViewer x:Name="PART_ContentHost" VerticalAlignment="{TemplateBinding VerticalContentAlignment}"/>
                  </Grid>
                </Border>
                <ControlTemplate.Triggers>
                  <Trigger Property="Text" Value=""><Setter TargetName="Hint" Property="Visibility" Value="Visible"/></Trigger>
                  <Trigger Property="IsKeyboardFocused" Value="True"><Setter TargetName="B" Property="BorderBrush" Value="#63C5E0"/></Trigger>
                </ControlTemplate.Triggers>
              </ControlTemplate>
            </Setter.Value></Setter>
          </Style>
          <Style TargetType="CheckBox"><Setter Property="Foreground" Value="#ECEEF2"/><Setter Property="Margin" Value="0,8,12,8"/><Setter Property="Cursor" Value="Hand"/>
            <Setter Property="Template"><Setter.Value>
              <ControlTemplate TargetType="CheckBox">
                <StackPanel Orientation="Horizontal" Background="Transparent">
                  <Border x:Name="B" Width="18" Height="18" CornerRadius="4" Background="#1A1D23" BorderBrush="#5A6372" BorderThickness="1" VerticalAlignment="Center">
                    <Path x:Name="M" Data="M3,8 L7,12 L13,4" Stroke="#08151B" StrokeThickness="2" Visibility="Collapsed"/>
                  </Border>
                  <ContentPresenter Margin="10,0,0,0" VerticalAlignment="Center"/>
                </StackPanel>
                <ControlTemplate.Triggers>
                  <Trigger Property="IsChecked" Value="True"><Setter TargetName="M" Property="Visibility" Value="Visible"/><Setter TargetName="B" Property="Background" Value="#63C5E0"/><Setter TargetName="B" Property="BorderBrush" Value="#63C5E0"/></Trigger>
                  <Trigger Property="IsKeyboardFocused" Value="True"><Setter TargetName="B" Property="BorderBrush" Value="#ECEEF2"/></Trigger>
                </ControlTemplate.Triggers>
              </ControlTemplate>
            </Setter.Value></Setter>
          </Style>
          <Style TargetType="ScrollBar">
            <Setter Property="Width" Value="10"/><Setter Property="Background" Value="Transparent"/>
            <Setter Property="Template"><Setter.Value>
              <ControlTemplate TargetType="ScrollBar">
                <Track x:Name="PART_Track" IsDirectionReversed="True">
                  <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType="Thumb">
                    <Border Background="#39404B" CornerRadius="4" Margin="2"/>
                  </ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
                </Track>
              </ControlTemplate>
            </Setter.Value></Setter>
            <Style.Triggers>
              <Trigger Property="Orientation" Value="Horizontal"><Setter Property="Visibility" Value="Collapsed"/></Trigger>
            </Style.Triggers>
          </Style>
        </ResourceDictionary>
        """);

    // Con "modo trabajo" no hay movimiento
    public static bool Calm => System.IO.File.Exists(System.IO.Path.Combine(Store.Folder, "trabajo.on"));

    // Entra subiendo suavemente
    public static void Rise(UIElement element, int delay = 0, double from = 14)
    {
        if (Calm) return;
        var move = new TranslateTransform(0, from);
        element.RenderTransform = move;
        element.Opacity = 0;
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var time = TimeSpan.FromMilliseconds(320);
        var wait = TimeSpan.FromMilliseconds(delay);
        element.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, time) { BeginTime = wait, EasingFunction = ease });
        move.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(from, 0, time) { BeginTime = wait, EasingFunction = ease });
    }
}
