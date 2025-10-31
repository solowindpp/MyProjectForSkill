using System;

namespace NXII.Battle.ECS
{
    public struct ECSProperty<T> where T : IEquatable<T>
    {
        private T _value;

        public bool IsChanged
        {
            get
            {
                if (LastValue == null && _value == null) return false;
                if (LastValue == null || _value == null) return true;
                return !LastValue.Equals(_value);
            }
        }

        public T Value
        {
            get => _value;
            set
            {
                if ((_value == null && value != null) || (value == null && _value != null) || !_value.Equals(value))
                {
                    this.LastValue = _value;
                    _value = value;
                }
            }
        }

        public T LastValue { get; private set; }


        public ECSProperty(T v)
        {
            this._value = v;
            this.LastValue = default;
        }

        /// <summary>
        /// 重置
        /// </summary>
        public void Reset()
        {
            this._value = this.LastValue;
        }
    }
}