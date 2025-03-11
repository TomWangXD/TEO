namespace TEO.IndiumFormSubs.Modules
{
    public class FormState
    {
        private List<Tuple<string, object>>? datasets;

        public void Add(string datasetname, object item)
        {
            if (datasets == null)
            {
                datasets = new List<Tuple<string, object>>();
            }
            Tuple<string, object> thing = new Tuple<string, object>(datasetname, item);
            datasets.Add(thing);
            //   NotifyStateChanged();
        }

        public void Save(string datasetname, object item)
        {
            if (datasets == null)
            {
                Add(datasetname, item);
            }
            else
            {
                int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
                if (index != -1)
                {
                    datasets[index] = new Tuple<string, object>(datasetname, item);
                }
                else
                {
                    Add(datasetname, item);
                }
            }

            NotifyStateChanged();

        }

        public void SetProperty(string datasetname, string fieldname, string value)
        {
            object obj = new object();
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                obj = datasets[index].Item2;
                var prop = obj.GetType().GetProperty(fieldname);
                prop.SetValue(obj, value, null);
                datasets[index] = new Tuple<string, object>(datasetname, obj);
            }
            NotifyStateChanged();

        }

        public bool Exists(string datasetname)
        {
            bool result = false;
            if (datasets != null)
            {
                int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
                if (index != -1)
                {
                    result = true;
                }
            }
            return result;
        }

        public List<Tuple<string, object>> Get()
        {
            return datasets;
        }

        //public object Select(string datasetname)
        //{
        //    object result = new object();
        //    foreach (var lst in datasets)
        //    {
        //        if (lst.Item1.Equals(datasetname))
        //        {
        //            result = lst.Item2;
        //        }
        //    }
        //    return result;
        //}

        //public async Task<object> SelectAsync(string datasetname)
        //{
        //    object result = new object();
        //    foreach (var lst in datasets)
        //    {
        //        if (lst.Item1.Equals(datasetname))
        //        {
        //            result = lst.Item2;
        //        }
        //    }
        //    return result;
        //}
        public object Select(string datasetname)
        {
            object result = new object();
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                result = datasets[index].Item2;
                return result;

            }
            else
            {
                return null;
            }


        }

        public async Task<object> SelectAsync(string datasetname)
        {
            object result = new object();
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                result = datasets[index].Item2;
                return result;

            }
            else
            {
                return null;
            }
        }


        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();
    }

    public class GlobalState
    {
        private List<Tuple<string, object>>? datasets;

        public void Add(string datasetname, object item)
        {
            if (datasets == null)
            {
                datasets = new List<Tuple<string, object>>();
            }
            Tuple<string, object> thing = new Tuple<string, object>(datasetname, item);
            datasets.Add(thing);
        }

        public void Save(string datasetname, object item)
        {
            if (datasets == null)
            {
                Add(datasetname, item);
            }
            else
            {
                int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
                if (index != -1)
                {
                    datasets[index] = new Tuple<string, object>(datasetname, item);
                }
                else
                {
                    Add(datasetname, item);
                }
            }
            NotifyStateChanged();

        }

        public void SetProperty(string datasetname, string fieldname, string value)
        {
            object obj = new object();

            foreach (var lst in datasets)
            {
                if (lst.Item1.Equals(datasetname))
                {
                    obj = lst.Item2;
                    var prop = obj.GetType().GetProperty(fieldname);
                    prop.SetValue(obj, value, null);
                    datasets.Remove(lst);

                    break;
                }
            }
            Add(datasetname, obj);
        }

        public List<Tuple<string, object>> Get()
        {
            return datasets;
        }

        public bool Exists(string datasetname)
        {
            bool result = false;
            if (datasets != null)
            {
                int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
                if (index != -1)
                {
                    result = true;
                }
            }
            return result;
        }

        //public  object Select(string datasetname)
        //{
        //    object result = new object();
        //    foreach (var lst in datasets)
        //    {
        //        if (lst.Item1.Equals(datasetname))
        //        {
        //            result = lst.Item2;
        //        }
        //    }
        //    return result;
        //}

        //public async Task<object> SelectAsync(string datasetname)
        //{
        //    object result = new object();
        //    foreach (var lst in datasets)
        //    {
        //        if (lst.Item1.Equals(datasetname))
        //        {
        //            result = lst.Item2;
        //        }
        //    }
        //    return result;
        //}
        public object Select(string datasetname)
        {
            object result = new object();
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                result = datasets[index].Item2;
                return result;

            }
            else
            {
                return null;
            }


        }

        public async Task<object> SelectAsync(string datasetname)
        {
            object result = new object();
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                result = datasets[index].Item2;
                return result;

            }
            else
            {
                return null;
            }
        }



        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();
    }


    public class ErrorState
    {
        private List<Tuple<string, object>>? datasets;

        public void Add(string datasetname, object item)
        {
            if (datasets == null)
            {
                datasets = new List<Tuple<string, object>>();
            }
            Tuple<string, object> thing = new Tuple<string, object>(datasetname, item);
            datasets.Add(thing);
            //  NotifyStateChanged();
        }

        public void Save(string datasetname, object item)
        {
            if (datasets == null)
            {
                Add(datasetname, item);
            }
            else
            {
                int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
                if (index != -1)
                {
                    datasets[index] = new Tuple<string, object>(datasetname, item);
                }
                else
                {
                    Add(datasetname, item);
                }
            }


            NotifyStateChanged();
        }


        public void Delete(string datasetname)
        {
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                try
                {
                    datasets.RemoveAt(index);
                }
                catch (Exception ex)
                {
                    var msg = ex.Message;
                }
            }
            else
            {
            }
            NotifyStateChanged();
        }

        public void SetProperty(string datasetname, string fieldname, string value)
        {
            object obj = new object();
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                obj = datasets[index].Item2;
                var prop = obj.GetType().GetProperty(fieldname);
                prop.SetValue(obj, value, null);
                datasets[index] = new Tuple<string, object>(datasetname, obj);
            }
            NotifyStateChanged();

        }

        public List<Tuple<string, object>> Get()
        {
            return datasets;
        }
        public bool Exists(string datasetname)
        {
            bool result = false;
            if (datasets != null)
            {
                int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
                if (index != -1)
                {
                    result = true;
                }
            }
            return result;
        }


        public object Select(string datasetname)
        {
            object result = new object();
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                result = datasets[index].Item2;
                return result;

            }
            else
            {
                return null;
            }


        }

        public async Task<object> SelectAsync(string datasetname)
        {
            object result = new object();
            int index = datasets.FindLastIndex(c => c.Item1 == datasetname);
            if (index != -1)
            {
                result = datasets[index].Item2;
                return result;

            }
            else
            {
                return null;
            }
        }

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();
    }

}
