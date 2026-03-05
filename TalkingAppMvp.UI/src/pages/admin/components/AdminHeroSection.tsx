import { HERO_CONTENT } from '../data';
import type { AdminTabKey } from '../types';

type AdminHeroSectionProps = {
  activeTab: AdminTabKey;
};

const AdminHeroSection = ({ activeTab }: AdminHeroSectionProps) => {
  const content = HERO_CONTENT[activeTab];
  const Icon = content.Icon;

  return (
    <section className="h-full min-h-0 rounded-2xl border border-[#BFC9D1] bg-white p-6">
      <div className="flex items-center gap-2">
        <span className="grid h-8 w-8 place-items-center rounded-lg bg-[#EAEFEF] text-[#25343F]">
          <Icon size={16} />
        </span>
        <p className="text-xs font-semibold uppercase tracking-[0.16em] text-[#25343F]/90">{content.eyebrow}</p>
      </div>
      <h2 className="mt-2 text-2xl font-semibold text-[#25343F]">{content.title}</h2>
      <p className="mt-2 text-sm text-[#25343F]/85">{content.description}</p>

      <div className="mt-5 space-y-2">
        {content.bullets.map((item) => (
          <div key={item} className="rounded-xl border border-[#BFC9D1]/75 bg-[#EAEFEF]/85 px-3 py-2 text-sm text-[#25343F]">
            {item}
          </div>
        ))}
      </div>
    </section>
  );
};

export type { AdminTabKey };
export default AdminHeroSection;

