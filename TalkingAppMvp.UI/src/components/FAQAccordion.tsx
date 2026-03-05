import { useState } from 'react';
import { ChevronDown, ChevronUp } from 'lucide-react';

interface FAQItem {
  question: string;
  answer: string;
}

interface FAQAccordionProps {
  items: FAQItem[];
}

const FAQAccordion = ({ items }: FAQAccordionProps) => {
  const [openIndex, setOpenIndex] = useState<number | null>(null);

  const toggleItem = (index: number) => {
    setOpenIndex(openIndex === index ? null : index);
  };

  return (
    <div className="max-w-3xl mx-auto space-y-4">
      {items.map((item, index) => (
        <div
          key={index}
          className="border border-[#FF9B51]/20 rounded-lg overflow-hidden bg-white shadow-sm hover:shadow-md transition-shadow"
        >
          <button
            onClick={() => toggleItem(index)}
            className="w-full px-6 py-4 text-left flex items-center justify-between hover:bg-[#FF9B51]/5 transition-colors"
          >
            <span className="font-semibold text-[#25343F] pr-4">{item.question}</span>
            {openIndex === index ? (
              <ChevronUp className="w-5 h-5 text-[#FF9B51] flex-shrink-0" />
            ) : (
              <ChevronDown className="w-5 h-5 text-[#FF9B51] flex-shrink-0" />
            )}
          </button>
          {openIndex === index && (
            <div className="px-6 pb-4 border-t border-[#FF9B51]/10">
              <p className="text-[#25343F]/70 leading-relaxed pt-4">{item.answer}</p>
            </div>
          )}
        </div>
      ))}
    </div>
  );
};

export default FAQAccordion;