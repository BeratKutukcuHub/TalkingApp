const AuthHeroPanel = () => {
  return (
    <aside className="relative hidden h-full overflow-hidden rounded-[1.4rem] border border-[#BFC9D1]/80 p-6 text-[#EAEFEF] lg:block">
      <div className="absolute inset-0 bg-gradient-to-br from-[#25343F] via-[#25343F] to-[#FF9B51]" />
      <div className="absolute -left-14 top-6 h-[22rem] w-[22rem] rounded-full bg-[radial-gradient(circle,#EAEFEF44_0%,transparent_70%)]" />
      <div className="absolute -bottom-20 right-[-4.5rem] h-[22rem] w-[22rem] rounded-full bg-[radial-gradient(circle,#FF9B5166_0%,transparent_68%)]" />
      <div className="absolute inset-0 bg-[linear-gradient(130deg,rgba(234,239,239,0.18),transparent_40%,rgba(191,201,209,0.3)_75%,rgba(255,155,81,0.35))]" />

      <div className="relative flex h-full flex-col rounded-[1.2rem] border border-[#EAEFEF]/85 p-6">
        <p className="text-[10px] font-semibold uppercase tracking-[0.28em] text-[#EAEFEF]/85">Ilham Veren Not</p>

        <div className="mt-auto space-y-2">
          <h2 className="max-w-xs text-4xl font-semibold leading-[1.06]">
            Ihtiyacin Olan
            <br />
            Her Seyi Kur
          </h2>
          <p className="max-w-sm text-xs text-[#EAEFEF]/80">
            Toplulugunu tek merkezde yonet, iletisim akisini hizlandir, ekip ritmini koru.
          </p>
        </div>
      </div>
    </aside>
  );
};

export default AuthHeroPanel;
