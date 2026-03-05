import type { Feature } from '../types';

type Props = {
  features: Feature[];
};

const FeaturesSection = ({ features }: Props) => {
  return (
    <section className="py-20 bg-white">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="text-center mb-16">
          <h2 className="text-3xl sm:text-4xl font-bold text-[#25343F] mb-4">Güçlü Özellikler</h2>
          <p className="text-lg text-[#25343F]/60 max-w-2xl mx-auto">
            Ekibinizin iletişimini ve işbirliğini güçlendiren kapsamlı özellik seti
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
          {features.map((feature, index) => {
            const Icon = feature.icon;
            return (
              <div
                key={index}
                className="p-6 rounded-2xl border border-[#FF9B51]/10 hover:border-[#FF9B51]/30 hover:shadow-lg transition-all"
              >
                <div className="w-12 h-12 rounded-lg bg-gradient-to-br from-[#FF9B51]/20 to-[#FF9B51]/10 flex items-center justify-center mb-4">
                  <Icon className="w-6 h-6 text-[#FF9B51]" />
                </div>
                <h3 className="text-lg font-semibold text-[#25343F] mb-2">{feature.title}</h3>
                <p className="text-[#25343F]/60">{feature.description}</p>
              </div>
            );
          })}
        </div>
      </div>
    </section>
  );
};

export default FeaturesSection;