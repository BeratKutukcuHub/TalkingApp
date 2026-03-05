import type { NavItem, NavKey } from '../../../types';

type RailNavButtonsProps = {
  items: NavItem[];
  activeNav: NavKey;
  isRailExpanded: boolean;
  isMobile?: boolean;
  onSelect: (key: NavKey) => void;
};

const RailNavButtons = ({ items, activeNav, isRailExpanded, isMobile = false, onSelect }: RailNavButtonsProps) => {
  const primaryItems = items.slice(0, 4);
  const settingsItem = items[4];

  return (
    <div className="flex h-full min-h-0 flex-col">
      <div className="space-y-2">
        {primaryItems.map((item) => {
          const Icon = item.icon;
          const isActive = activeNav === item.key;

          return (
            <button
              key={item.key}
              type="button"
              onClick={() => onSelect(item.key)}
              aria-label={item.label}
              title={item.label}
              aria-pressed={isActive}
              className={`flex w-full min-w-0 items-center rounded-xl px-2 py-2 text-xs font-semibold transition ${
                isActive ? 'bg-[#FF9B51] text-[#25343F]' : 'bg-[#EAEFEF]/8 text-[#EAEFEF] hover:bg-[#EAEFEF]/16'
              } ${isRailExpanded && !isMobile ? 'justify-start gap-2' : 'justify-center'}`}
            >
              <span className="grid h-4 w-4 min-h-4 min-w-4 place-items-center">
                <Icon size={16} />
              </span>
              {isRailExpanded && !isMobile && <span className="truncate">{item.label}</span>}
            </button>
          );
        })}
      </div>

      <div className="mt-auto">
        {settingsItem && (
          <button
            type="button"
            onClick={() => onSelect(settingsItem.key)}
            aria-label={settingsItem.label}
            title={settingsItem.label}
            aria-pressed={activeNav === settingsItem.key}
            className={`flex w-full min-w-0 items-center rounded-xl px-2 py-2 text-xs font-semibold transition ${
              activeNav === settingsItem.key
                ? 'bg-[#FF9B51] text-[#25343F]'
                : 'bg-[#EAEFEF]/8 text-[#EAEFEF] hover:bg-[#EAEFEF]/16'
            } ${isRailExpanded && !isMobile ? 'justify-start gap-2' : 'justify-center'}`}
          >
            <span className="grid h-4 w-4 min-h-4 min-w-4 place-items-center">
              <settingsItem.icon size={16} />
            </span>
            {isRailExpanded && !isMobile && <span className="truncate">{settingsItem.label}</span>}
          </button>
        )}
      </div>
    </div>
  );
};

export default RailNavButtons;
