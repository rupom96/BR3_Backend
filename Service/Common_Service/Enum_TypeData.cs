
namespace Service.Common_Service
{
    public class Enum_TypeData
    {


        public enum Db_OperationTypeEnum
        {
            Add, Edit, Delete, AddView, EditView, AddCopy
        }

        public enum imgFolderEnum
        {
            mediaUpload
        }

        public enum ActionType { Index = 1, Create, Edit, Delete, Details, Search, Close };
        public enum FileType { IMAGE = 1, TEXT, PDF, XML, PPT, DOCUMENT, EXCEL };
        public enum EVENTS { PRODUCT = 1, SALES, BUYER };
        public enum FileFor { LOGO = 1, BANER, ICON, GALARY };
        public enum OperationMode { Add = 1, Edit, Delete, Report, Clear, Search, Close };
        public enum VoucherType { Journal = 1, Receive, Payment, Transfer, Other, Debit, Credit };
        public enum AccountBalanceType { Debit = 1, Credit };
        public enum BuyerSupplierType { Buyer = 1, Supplier, Combined };
        public enum CurrencyType { Base = 1, Secondary };
        public enum HelpType { Text = 1, Video };
        public enum StockInType { C = 1, A, LP, SR, TI, TR };
        public enum DropDownListName
        {
            PartShipmentNo,
            AccGroup,
            AccSubGroup,
            Accounts,
            BankAccountType,
            Area,
            Buyer,
            BuyerGroup,
            BuyerGrading,
            Brand,
            Categoty,
            Company,
            ControlAccount,
            Country,
            ConversionBatch,
            CreditNoteType,
            DebitCredit,
            Department,
            District,
            Division,
            DeliveryLocation,
            Employee,
            GetAgentType,
            GetYear,
            InstallmentNo,
            InvoiceNo,
            Location,
            ModelNo,
            PaymentTerm,
            Product,
            ProductGroup,
            Project,
            ProjectGroup,
            PrimaryCurrencies,
            Region,
            RegionMaster,
            RequestedBy,
            RequestRequisitionBy,
            RequisitionNo,
            SubsidiaryAccount,
            SecondaryCurrencies,
            TypeOf,

            YesNo,
            AssignedUnAssigned,
            YearPeriod,
            PurchaseCurrentStock,

            MonthDuration,
            MrMsMrs,
            Profession,
            PurchaseNoWithStockQty,
            Source,
            Follower,
            BuyerStatus,
            CommunicationType,
            SecurityUserByLevel,
            SecurityUser,
            Supplier,
            TrueFalse,
            UnitType,
            SalesOrder,
            ProductSerial,
            BiznessEventType,
            DiscountType,
            ChqEnCash,
            PaymentMode,
            Bank,
            SecretQuestion,
            Level,
            SubGroup,
            Color,
            Capacity,
            ProductType,
            BiznessEvent,
            Category,
            Model,
            BuyerCode,
            SalesType,
            LCNo,
            LifetimeWarranty,
            PurchaseNo,
            Purchase,
            Payment,
            Bearer,
            Agent,
            Importer,
            PurchaseDiscount,
            CostSheet,
            PIvoice,
            LCAccounts,
            LTRAccounts,
            DutyAccounts,
            SerialNo,
            AdditionalSerialNo,
            ManufacturingDate,
            ExpairyDate,
            Voucher,
            LPurchaseIn,
            ProductSerialAvailable,
            SupplierGroup,
            OrderNO,
            Option,
            ProductName,
            ComplainNo,
            ConversionBatchNo,
            TransferNo,
            WarehouseFrom,
            WarehouseTo,
            //ConversionBatchNo,
            TransferFrom,
            TransferTo,
            StockFrom,
            StockTo,
            StockTransferInvoiceNoForReceive,
            AdjustmentType,
            StockAdjustmentNature,
            WarehouseForStockAdjustment,
            ManufacturExpireType,
            Designation,
            Sex,
            ReportButtonType,
            ShipmentMode,
            PriceStyle,
            ImportersBank,
            SuppliersBank,
            CreditListType,
            PInvoice,
            SecondaryUnitType,
            PackagingUnitType,
            ApprovalStatus,
            BuyerPhone,
            DateSearchType,
            EditOptions,
            CorpQuotation,
            PrincipalsBank,
            LedgerAdjustment,
            RMAAdjustment,
            Tax,
            Ah_District,
            Ah_SubDistrict,
            Ah_Area,
            Ah_LandMark,
            TransferTo_ParentLocation,
            TransferFrom_Parent,
            Ah_Division,
            Child_Location,
            Reasons,
            PriceType,
            Tower,
            ChargeType
        };

        public enum Bizness_Event
        {
            Depreciation,/////added by Mirza Ikteder on Aug-18-2018
            AssetStatusChange,/////added by Mirza Ikteder on Aug-11-2018
            FixedAsset,/////added by Atiq on 04/Aug/2018 
            AssetPositionChange,/////added by Himel on 08/Aug/2018 
            AssetDisposal,/////added by Mirza Ikteder on Apr-17-2019
            SupportTicketNo,
            Sales,
            Purchase,
            StockAdjustment,
            StockTransfer,
            ComplainReceive,
            ReplcementIn,
            Adjustment,
            RMAAdjustment,
            PreImportIn,
            ImportIn,
            Collection,
            Payment,
            Challan,
            PartyLedgerAdjustment,
            Invoice,
            CreditNote,
            CreditNoteRequisition,
            DebitNote,
            SalesReturn,
            Col_LiabilityTransferRec_InvCompany,
            Col_LiabilityTransferRec_OthersCompany,
            Pay_LiabilityTransferRec_InvCompany,
            Pay_LiabilityTransferRec_OthersCompany,
            PInvoice,
            Customer,
            Supplier,
            PurchaseReturn,
            TransferInvoice,
            TransferNo,
            StockInTransit,
            TransferReceive,
            ReplacementOut,
            CustomerDelivery,
            ConversionBatch,
            Conversion,
            Voucher,
            Indent,
            CorporateQuotation,
            RetailSales,
            GatePass,
            AdjustmentClaim,
            PurchaseOrder,
            WorkOrder,/////added by fahim on 15/MAR/2018 mantis #4599
            PaymentRequisition,/////added by fahim on 21/MAR/2018 mantis #4604
            ProcurementRequisition,
            ImportProcedure,
            Debit,
            Credit,
            Contra,
            BuyerVisitConvence,
            EmployeeSalaryGenerate,
            EmployeeSalaryPayment,
            EmployeeSalaryPaymentAdj,
            JobOrder,
            SalesOrderNo,
            PInvoiceExport,
            CSSheet,
            SiteSurvey,
            GRN,
            ChallanReturn,
            PartyLedgerAdjustmentSupplier,   // TOWSIF 31 DEC 2019
            CondCreditLimitRequisition,
            ServiceCall,
            ServiceRevenue,
            ServicePaybale,

            InstallationRequest,
            LiabilityTransferPay,
            LiabilityTransferRec,
            BillSettelmentPay,


        };

        public enum TermsType
        {
            TermsAndCondition,
            PaymentTerms
        }
        public enum Bizness_Event_Type
        {
            Regular,
            SRSalaryAdjustment,
            ServiceCall = 1

        };

        public enum AlertMessage
        {
            BankGuaranteeAlert,
            FDRAlert
        }

        public static class Common
        {
            public static string? LANGUAGE { get; set; }
        }

        public enum AUTO_ID_FOR
        {
            Event = 1,
            Voucher
        };

        public enum Payment_Mode
        {
            Cash,
            Credit
        };

        public static class CommonValues
        {
            public const string DefaultProject = "General";
            //public const string CopyrightTitle = "Copyright &#64; 2016 The Databiz Software Limited. All rights reserved.";
            public const string CopyrightTitle = "Copyright © 2017 The Databiz Software Limited. All rights reserved.";
            //1 - Normal
            //2 - Security
            public const string SoftwareVersionNoShow = "Version - 2.18.628(05 Apr 2022)";
            //public const string SoftwareVersionNoShow = "Version - Company configuration 1.0.4";
            //public const string SoftwareVersionNoShow = "Version - Project Management 1.0.0";
        }
    }
}
