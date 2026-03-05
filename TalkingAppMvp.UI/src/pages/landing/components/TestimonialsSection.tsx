import type { Testimonial } from '../types';

type Props = {
  testimonials: Testimonial[];
};

const TestimonialsSection = ({ testimonials }: Props) => {
  return (
    <section className="py-20 bg-white">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="text-center mb-16">
          <h2 className="text-3xl sm:text-4xl font-bold text-[#25343F] mb-4">Kullanıcılarımız Ne Diyor?</h2>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
          {testimonials.map((t, idx) => (
            <div
              key={idx}
              className="p-6 rounded-2xl border border-[#FF9B51]/10 hover:border-[#FF9B51]/30 hover:shadow-lg transition-all text-center"
            >
              <div className="text-4xl mb-4">{t.avatar}</div>
              <h3 className="text-lg font-semibold text-[#25343F] mb-1">{t.name}</h3>
              <p className="text-sm text-[#25343F]/70 mb-2">{t.role}</p>
              <p className="text-[#25343F]/60 text-sm">{t.text}</p>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
};

export default TestimonialsSection;