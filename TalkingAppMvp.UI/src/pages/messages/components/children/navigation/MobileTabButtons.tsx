import type { NavItem, NavKey } from '../../../types';

type MobileTabButtonsProps = {
  items: NavItem[];
  activeNav: NavKey;
  onSelect: (key: NavKey) => void;
};

const MobileTabButtons = ({ items, activeNav, onSelect }: MobileTabButtonsProps) => {
  return (
    <>
      {items.map((item) => {
        const Icon = item.icon;
        const isActive = activeNav === item.key;

        return (
          <button
            key={item.key}
            type="button"
            onClick={() => onSelect(item.key)}
            aria-label={item.label}
            title={item.label}
            className={`flex w-full items-center justify-center rounded-lg px-1 py-2 transition ${
              isActive ? 'bg-white text-[#25343F]' : 'bg-white/15 text-white hover:bg-white/25'
            }`}
          >
            <span className="grid h-4 w-4 place-items-center">
              <Icon size={14} />
            </span>
          </button>
        );
      })}
    </>
  );
};

export default MobileTabButtons;
