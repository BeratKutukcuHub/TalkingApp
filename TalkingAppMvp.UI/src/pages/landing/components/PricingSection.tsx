import type { Plan } from '../types';

type Props = {
  plans: Plan[];
};

const PricingSection = ({ plans }: Props) => {
  return (
    <section className="py-20">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="text-center mb-16">
          <h2 className="text-3xl sm:text-4xl font-bold text-[#25343F] mb-4">Uygun Fiyatlandırma Planları</h2>
          <p className="text-lg text-[#25343F]/60 max-w-2xl mx-auto">
            Her bütçe ve ihtiyaç için bir plan seçin. İstediğiniz zaman yükseltin.
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
          {plans.map((plan, index) => (
            <div
              key={index}
              className={`rounded-2xl p-8 transition-all ${
                plan.popular
                  ? 'bg-gradient-to-br from-[#FF9B51]/95 to-[#ff8628] text-white border-2 border-[#FF9B51] shadow-2xl transform scale-105'
                  : 'bg-white border-2 border-[#FF9B51]/10 hover:border-[#FF9B51]/30'
              }`}
            >
              {plan.popular && (
                <div className="inline-block px-3 py-1 bg-white/20 text-white text-sm font-semibold rounded-full mb-4">
                  En Popüler
                </div>
              )}
              <h3 className="text-xl font-semibold mb-2">{plan.name}</h3>
              <p className="text-3xl font-bold mb-1">{plan.price}</p>
              <p className="text-sm text-[#25343F]/70 mb-4">{plan.period}</p>
              <ul className="space-y-2">
                {plan.features.map((f, idx) => (
                  <li key={idx} className="text-[#25343F]/80 text-sm">
                    • {f}
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
};

export default PricingSection;