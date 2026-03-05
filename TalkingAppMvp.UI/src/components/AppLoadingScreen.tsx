type AppLoadingScreenProps = {
  fullscreen?: boolean;
};

const AppLoadingScreen = ({ fullscreen = true }: AppLoadingScreenProps) => {
  return (
    <section
      className={`relative overflow-hidden ${fullscreen ? 'h-screen w-full' : 'h-full min-h-0 w-full rounded-2xl border border-[#BFC9D1]'}`}
      style={{ backgroundColor: '#EAEFEF' }}
    >
      <div className="pointer-events-none absolute inset-0 opacity-60 ta-loading-grid" />
      <div className="pointer-events-none absolute -left-16 top-0 h-64 w-64 rounded-full ta-loading-blob-one" />
      <div className="pointer-events-none absolute -bottom-20 right-[-2rem] h-72 w-72 rounded-full ta-loading-blob-two" />

      <div className="relative grid h-full place-items-center">
        <div className="flex flex-col items-center gap-3">
          <div className="grid h-16 w-16 place-items-center rounded-2xl ta-logo-glow">
            <span className="text-lg font-black tracking-wide text-[#25343F]">TA</span>
          </div>
          <p className="text-sm font-semibold text-[#25343F]">TalkingApp</p>
        </div>
      </div>
    </section>
  );
};

export default AppLoadingScreen;
