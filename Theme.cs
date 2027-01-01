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
    public static readonly Brush Paper = Of("#F7F4EE"), Side = Of("#EDE8DF"), Card = Of("#FFFDF9"), Line = Of("#DDD6CA"),
        Ink = Of("#23211E"), Soft = Of("#6F695F"), Accent = Of("#1D5C7A"), Warn = Of("#A4491F");

    public static ResourceDictionary Styles() => (ResourceDictionary)XamlReader.Parse("""
        <ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
          <Style TargetType="Button">
            <Setter Property="Background" Value="#FFFDF9"/><Setter Property="Foreground" Value="#23211E"/>
            <Setter Property="BorderBrush" Value="#CFC7B9"/><Setter Property="Padding" Value="14,6"/>
            <Setter Property="Margin" Value="0,0,10,10"/><Setter Property="Cursor" Value="Hand"/>
            <Setter Property="RenderTransformOrigin" Value="0.5,0.5"/><Setter Property="MinHeight" Value="36"/><Setter Property="HorizontalContentAlignment" Value="Center"/>
            <Setter Property="Template"><Setter.Value>
              <ControlTemplate TargetType="Button">
                <Grid>
                  <Border x:Name="B" CornerRadius="6" Background="{TemplateBinding Background}" BorderBrush="{TemplateBinding BorderBrush}" BorderThickness="1"/>
                  <Border x:Name="H" CornerRadius="6" Background="#23211E" Opacity="0"/>
                  <ContentPresenter Margin="{TemplateBinding Padding}" HorizontalAlignment="{TemplateBinding HorizontalContentAlignment}" VerticalAlignment="Center"/>
                </Grid>
                <ControlTemplate.Triggers>
                  <Trigger Property="IsMouseOver" Value="True">
                    <Trigger.EnterActions><BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetName="H" Storyboard.TargetProperty="Opacity" To="0.07" Duration="0:0:0.14"/></Storyboard></BeginStoryboard></Trigger.EnterActions>
                    <Trigger.ExitActions><BeginStoryboard><Storyboard><DoubleAnimation Storyboard.TargetName="H" Storyboard.TargetProperty="Opacity" To="0" Duration="0:0:0.22"/></Storyboard></BeginStoryboard></Trigger.ExitActions>
                  </Trigger>
                  <Trigger Property="IsKeyboardFocused" Value="True"><Setter TargetName="B" Property="BorderBrush" Value="#1D5C7A"/></Trigger>
                  <Trigger Property="IsPressed" Value="True"><Setter Property="RenderTransform"><Setter.Value><ScaleTransform ScaleX="0.97" ScaleY="0.97"/></Setter.Value></Setter></Trigger>
                  <Trigger Property="IsEnabled" Value="False"><Setter Property="Opacity" Value="0.45"/></Trigger>
                </ControlTemplate.Triggers>
              </ControlTemplate>
            </Setter.Value></Setter>
          </Style>
          <Style TargetType="TextBox"><Setter Property="VerticalContentAlignment" Value="Stretch"/>
            <Setter Property="Foreground" Value="#23211E"/><Setter Property="Background" Value="#FFFDF9"/>
            <Setter Property="BorderBrush" Value="#CFC7B9"/><Setter Property="Padding" Value="11,7"/>
            <Setter Property="Margin" Value="0,0,10,10"/><Setter Property="CaretBrush" Value="#1D5C7A"/>
            <Setter Property="Template"><Setter.Value>
              <ControlTemplate TargetType="TextBox">
                <Border x:Name="B" CornerRadius="6" Background="{TemplateBinding Background}" BorderBrush="{TemplateBinding BorderBrush}" BorderThickness="1">
                  <Grid>
                    <TextBlock x:Name="Hint" Text="{TemplateBinding Tag}" Margin="{TemplateBinding Padding}" Foreground="#9A9388" VerticalAlignment="{TemplateBinding VerticalContentAlignment}" IsHitTestVisible="False" Visibility="Collapsed" TextWrapping="Wrap"/>
                    <ScrollViewer x:Name="PART_ContentHost" VerticalAlignment="{TemplateBinding VerticalContentAlignment}"/>
                  </Grid>
                </Border>
                <ControlTemplate.Triggers>
                  <Trigger Property="Text" Value=""><Setter TargetName="Hint" Property="Visibility" Value="Visible"/></Trigger>
                  <Trigger Property="IsKeyboardFocused" Value="True"><Setter TargetName="B" Property="BorderBrush" Value="#1D5C7A"/></Trigger>
                </ControlTemplate.Triggers>
              </ControlTemplate>
            </Setter.Value></Setter>
          </Style>
          <Style TargetType="CheckBox"><Setter Property="Foreground" Value="#23211E"/><Setter Property="Margin" Value="0,8,12,8"/></Style>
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
