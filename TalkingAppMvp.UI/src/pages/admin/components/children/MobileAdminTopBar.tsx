import { Menu } from 'lucide-react';

type MobileAdminTopBarProps = {
  isMobileMenuOpen: boolean;
  onOpenMenu: () => void;
};

const MobileAdminTopBar = ({ isMobileMenuOpen, onOpenMenu }: MobileAdminTopBarProps) => {
  return (
    <section className="rounded-2xl border border-[#BFC9D1] bg-white p-2 md:hidden">
      <div className="flex items-center justify-between gap-2">
        <button
          type="button"
          onClick={onOpenMenu}
          aria-label={isMobileMenuOpen ? 'Menuyu kapat' : 'Menuyu ac'}
          className="grid h-8 w-8 place-items-center rounded-lg border border-[#BFC9D1] bg-[#EAEFEF] text-[#25343F]"
        >
          <Menu size={15} />
        </button>

        <div className="flex items-center gap-2">
          <div className="grid h-8 w-8 place-items-center rounded-xl bg-[#FF9B51] text-xs font-black text-[#25343F]">TA</div>
          <p className="text-xs font-semibold tracking-wide">TalkingApp</p>
        </div>
      </div>
    </section>
  );
};

export default MobileAdminTopBar;
