using CommunityToolkit.Maui;
using Microsoft.Maui.Animations;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Handlers;

// Runs .NET MAUI without a platform, so that the popup and its layout can be checked on any computer
static class HeadlessApp
{
	static IMauiContext? mauiContext;

	public static Window Start()
	{
		DispatcherProvider.SetCurrent(new ImmediateDispatcherProvider());

		var mauiApp = MauiApp.CreateBuilder().UseMauiApp<App>().UseMauiCommunityToolkit().Build();
		var app = (App)mauiApp.Services.GetRequiredService<IApplication>();
		mauiContext = new HeadlessContext(mauiApp.Services);
		IPlatformApplication.Current = app;

		app.Handler = new HeadlessApplicationHandler();
		app.Handler.SetMauiContext(mauiContext);

		var window = new Window { Page = new ContentPage() };
		app.OpenWindow(window);

		return window;
	}

	public static void AttachHandlers(VisualElement root)
	{
		foreach (var element in root.GetVisualTreeDescendants().OfType<VisualElement>())
		{
			var handler = new HeadlessViewHandler();
			handler.SetMauiContext(mauiContext ?? throw new InvalidOperationException("The app has not started"));
			element.Handler = handler;
		}
	}

	public static async Task WaitUntilShown(this Task showPopupTask, Window window)
	{
		while (window.Navigation.ModalStack.Count is 0)
		{
			if (showPopupTask.IsCompleted)
			{
				await showPopupTask;
			}

			await Task.Delay(10);
		}
	}

	sealed class App(IServiceProvider services) : Application, IPlatformApplication
	{
		public IServiceProvider Services { get; } = services;

		public IApplication Application => this;
	}

	sealed class HeadlessViewHandler() : ViewHandler<IView, object>(ViewMapper)
	{
		protected override object CreatePlatformView() => new();

		// A label has no size without a platform: give it a fixed one
		public override Size GetDesiredSize(double widthConstraint, double heightConstraint) => VirtualView is IContentView contentView
			? contentView.CrossPlatformMeasure(widthConstraint, heightConstraint)
			: new Size(100, 20);

		public override void PlatformArrange(Rect frame)
		{
		}
	}

	sealed class HeadlessApplicationHandler() : ElementHandler<IApplication, object>(applicationMapper, applicationCommandMapper)
	{
		static readonly IPropertyMapper<IApplication, HeadlessApplicationHandler> applicationMapper = new PropertyMapper<IApplication, HeadlessApplicationHandler>(ElementMapper);

		static readonly CommandMapper<IApplication, HeadlessApplicationHandler> applicationCommandMapper = new(ElementCommandMapper)
		{
			[nameof(IApplication.OpenWindow)] = OpenWindow
		};

		protected override object CreatePlatformElement() => new();

		static void OpenWindow(HeadlessApplicationHandler handler, IApplication application, object? args)
		{
			if (handler.MauiContext is IMauiContext context && args is OpenWindowRequest { State: IPersistedState state })
			{
				application.CreateWindow(new ActivationState(context, state));
			}
		}
	}

	sealed class HeadlessContext(IServiceProvider services) : IMauiContext
	{
		public IServiceProvider Services { get; } = services;

		public IMauiHandlersFactory Handlers { get; } = services.GetRequiredService<IMauiHandlersFactory>();

		public IAnimationManager AnimationManager { get; } = services.GetRequiredService<IAnimationManager>();
	}

	sealed class ImmediateDispatcherProvider : IDispatcherProvider
	{
		static readonly ImmediateDispatcher dispatcher = new();

		public IDispatcher GetForCurrentThread() => dispatcher;
	}

	sealed class ImmediateDispatcher : IDispatcher
	{
		public bool IsDispatchRequired => false;

		public IDispatcherTimer CreateTimer() => throw new NotSupportedException();

		public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();

		public bool Dispatch(Action action)
		{
			action();
			return true;
		}
	}
}
