import { Dispatch, SetStateAction, useState } from 'react';

interface WarmSubjectState {
  name: string;
  customer: string;
  region: string;
  temperature: number;
  totalArea: string;
}

export interface UseWarmSubjectCtrlReturn {
  currentKey: string;
  state: WarmSubjectState;
  handleChange: (value: any, name: string) => void;
  setState: Dispatch<SetStateAction<WarmSubjectState>>;
}

export const useWarmSubjectCtrl = () => {
  const [currentKey, setCurrentKey] = useState<string>('');
  const [state, setState] = useState({
    name: '',
    customer: '',
    region: '',
    temperature: 0,
    totalArea: ''
  });

  const handleChange = (value: any, name: string) => {
    setCurrentKey(name);
    setState((prev) => ({ ...prev, [name]: value }));
  };

  return {
    currentKey,
    state,
    handleChange,
    setState
  } as UseWarmSubjectCtrlReturn;
};
