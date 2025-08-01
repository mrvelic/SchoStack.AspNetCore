using System;
using System.Threading.Tasks;
using HtmlTags;

namespace SchoStack.AspNetCore.HtmlConventions.Core
{
    public class Builder
    {
        public delegate bool ConditionDelegate(RequestData requestData);
        public delegate HtmlTag BuilderDelegate(RequestData requestData);
        public delegate HtmlTag PipelineBuilderDelegate(RequestData requestData);
        public delegate Task<HtmlTag> AsyncBuilderDelegate(RequestData requestData);
        public delegate Task<HtmlTag> AsyncPipelineBuilderDelegate(RequestData requestData);

        internal Builder(bool isAsync, ConditionDelegate condition)
        {
            IsAsync = isAsync;
            Condition = condition;
        }

        public Builder(ConditionDelegate condition, BuilderDelegate builder) 
            : this(false, condition)
        {
            BuilderFunc = builder;
        }

        public Builder(ConditionDelegate condition, PipelineBuilderDelegate builder)
            : this(false, condition)
        {
            BuilderFuncPipeline = builder;
        }

        public Builder(ConditionDelegate condition, AsyncBuilderDelegate builder)
            : this(true, condition)
        {
            BuilderFuncAsync = builder;
        }

        public Builder(ConditionDelegate condition, AsyncPipelineBuilderDelegate builder)
            : this(true, condition)
        {
            BuilderFuncPipelineAsync = builder;
        }

        public bool IsAsync { get; private set; }

        public ConditionDelegate Condition { get; private set; }
        public BuilderDelegate BuilderFunc { get; private set; }
        public PipelineBuilderDelegate BuilderFuncPipeline { get; private set; }

        public AsyncBuilderDelegate BuilderFuncAsync { get; private set; }
        public AsyncPipelineBuilderDelegate BuilderFuncPipelineAsync { get; private set; }
    }
}