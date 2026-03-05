type AdminHeaderProps = {
  adminName: string;
};

const AdminHeader = ({ adminName }: AdminHeaderProps) => {
  return (
    <header className="flex h-12 shrink-0 items-center justify-between rounded-2xl border border-[#BFC9D1] bg-white px-3 sm:h-14 sm:px-4">
      <div className="flex items-center gap-2">
        <div className="grid h-8 w-8 place-items-center rounded-xl bg-[#FF9B51] text-xs font-black text-[#25343F]">TA</div>
        <p className="text-xs font-semibold tracking-wide sm:text-sm">TalkingApp</p>
      </div>
      <div className="text-right">
        <p className="text-xs font-semibold text-[#25343F] sm:text-sm">
          Hos geldiniz<span className="hidden sm:inline">, {adminName}</span>
        </p>
        <p className="hidden text-xs text-[#25343F] sm:block">Admin Paneli</p>
      </div>
    </header>
  );
};

export default AdminHeader;

