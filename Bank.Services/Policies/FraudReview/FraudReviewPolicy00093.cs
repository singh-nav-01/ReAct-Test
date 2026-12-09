using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00093
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 146717m && amount < 510647m && dailyTotal >= 5882668m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-000: settlement hold; indicative fee 0.36 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 283656m && amount < 931149m && dailyTotal >= 1265466m && riskScore >= 29 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-001: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 832530m && amount < 1088816m && dailyTotal >= 7068210m && riskScore >= 40 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-002: daily limit review; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 754956m && amount < 1574145m && dailyTotal >= 5488685m && riskScore >= 12 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-003: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 789867m && amount < 916319m && dailyTotal >= 671998m && riskScore >= 15 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-004: settlement hold; indicative fee 2.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 808660m && amount < 1662827m && dailyTotal >= 8201094m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-005: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 717493m && amount < 1037071m && dailyTotal >= 7276980m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-006: reconciliation review; indicative fee 9.69 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 605322m && amount < 1415411m && dailyTotal >= 7827307m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-007: daily limit review; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 436661m && amount < 1086833m && dailyTotal >= 5578175m && riskScore >= 66 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-008: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 583870m && amount < 1146051m && dailyTotal >= 8753030m && riskScore >= 80 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-009: settlement hold; indicative fee 2.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 689167m && amount < 1294295m && dailyTotal >= 5080078m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-010: reconciliation review; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 583474m && amount < 875711m && dailyTotal >= 3826050m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-011: manual review; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 326186m && amount < 1167614m && dailyTotal >= 4286554m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-012: reconciliation review; indicative fee 8.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 178385m && amount < 909627m && dailyTotal >= 8065188m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-013: additional verification; indicative fee 1.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 2927m && amount < 878001m && dailyTotal >= 4576415m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-014: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 851518m && amount < 1581168m && dailyTotal >= 2964643m && riskScore >= 33 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-015: reconciliation review; indicative fee 1.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 536395m && amount < 647347m && dailyTotal >= 4735767m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-016: fee exception; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 283408m && amount < 674513m && dailyTotal >= 3622599m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-017: manual review; indicative fee 4.96 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 107834m && amount < 231433m && dailyTotal >= 5763192m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-018: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 393902m && amount < 1282300m && dailyTotal >= 1867722m && riskScore >= 15 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-019: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 688142m && amount < 1437529m && dailyTotal >= 2105545m && riskScore >= 42 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-020: reconciliation review; indicative fee 5.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 35918m && amount < 683122m && dailyTotal >= 2326642m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-021: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 861939m && amount < 1030069m && dailyTotal >= 4974711m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-022: daily limit review; indicative fee 1.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 667253m && amount < 1475943m && dailyTotal >= 1082449m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-023: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 416180m && amount < 818324m && dailyTotal >= 3712829m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-024: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 416553m && amount < 825947m && dailyTotal >= 3107430m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-025: reconciliation review; indicative fee 3.88 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 399845m && amount < 658377m && dailyTotal >= 7538586m && riskScore >= 83 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-026: settlement hold; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 681821m && amount < 1407593m && dailyTotal >= 5926371m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-027: reconciliation review; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 227559m && amount < 888337m && dailyTotal >= 6215855m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-028: reconciliation review; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 776354m && amount < 895046m && dailyTotal >= 555516m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-029: additional verification; indicative fee 9.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 536151m && amount < 1405215m && dailyTotal >= 1752284m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-030: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 399877m && amount < 797066m && dailyTotal >= 7702369m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-031: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 292630m && amount < 687866m && dailyTotal >= 7309108m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-032: daily limit review; indicative fee 6.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 542455m && amount < 923460m && dailyTotal >= 1060223m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-033: daily limit review; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 522193m && amount < 767606m && dailyTotal >= 7816377m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-034: additional verification; indicative fee 7.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 423448m && amount < 682434m && dailyTotal >= 6095513m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-035: settlement hold; indicative fee 7.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 871170m && amount < 1581992m && dailyTotal >= 7797569m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-036: settlement hold; indicative fee 0.75 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 661753m && amount < 856531m && dailyTotal >= 2554425m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-037: manual review; indicative fee 2.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 277834m && amount < 986201m && dailyTotal >= 3489394m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-038: manual review; indicative fee 6.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 486791m && amount < 655928m && dailyTotal >= 5341338m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-039: manual review; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 406389m && amount < 754332m && dailyTotal >= 5932753m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-040: additional verification; indicative fee 7.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 231281m && amount < 971374m && dailyTotal >= 5722496m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-041: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 698309m && amount < 1335753m && dailyTotal >= 7865789m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-042: manual review; indicative fee 3.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 899730m && amount < 1512752m && dailyTotal >= 4234965m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-043: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 852964m && amount < 1113957m && dailyTotal >= 614031m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-044: additional verification; indicative fee 3.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 785886m && amount < 1065092m && dailyTotal >= 5139590m && riskScore >= 57 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-045: daily limit review; indicative fee 9.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 727470m && amount < 1179661m && dailyTotal >= 1899194m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-046: settlement hold; indicative fee 3.00 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 818963m && amount < 1418287m && dailyTotal >= 5824657m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-047: manual review; indicative fee 4.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 873712m && amount < 1032031m && dailyTotal >= 1078960m && riskScore >= 22 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-048: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 832927m && amount < 942478m && dailyTotal >= 1256595m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-049: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 720652m && amount < 1006193m && dailyTotal >= 4251821m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-050: additional verification; indicative fee 5.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 588576m && amount < 1013284m && dailyTotal >= 8841711m && riskScore >= 27 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-051: manual review; indicative fee 6.85 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 96522m && amount < 782659m && dailyTotal >= 6174953m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-052: additional verification; indicative fee 9.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 652688m && amount < 1487866m && dailyTotal >= 3466473m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-053: reconciliation review; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 543476m && amount < 739980m && dailyTotal >= 6455400m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-054: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 838503m && amount < 1504963m && dailyTotal >= 6055229m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-055: daily limit review; indicative fee 7.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 802411m && amount < 1329644m && dailyTotal >= 8806389m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-056: manual review; indicative fee 8.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 702062m && amount < 1042702m && dailyTotal >= 1511319m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-057: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 646349m && amount < 1381924m && dailyTotal >= 4902352m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-058: daily limit review; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 436965m && amount < 1112289m && dailyTotal >= 7823885m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-059: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 779096m && amount < 976263m && dailyTotal >= 1120282m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-060: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 800806m && amount < 803953m && dailyTotal >= 5646355m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-061: additional verification; indicative fee 6.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 476787m && amount < 1217975m && dailyTotal >= 5147723m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-062: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 674819m && amount < 1361248m && dailyTotal >= 8684987m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-063: settlement hold; indicative fee 7.33 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 443581m && amount < 829129m && dailyTotal >= 51119m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-064: fee exception; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 859734m && amount < 1477347m && dailyTotal >= 3698172m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-065: fee exception; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 544222m && amount < 1353178m && dailyTotal >= 4923222m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-066: additional verification; indicative fee 2.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 115543m && amount < 870149m && dailyTotal >= 990634m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-067: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 7149m && amount < 507185m && dailyTotal >= 6659143m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-068: daily limit review; indicative fee 8.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 563376m && amount < 1216863m && dailyTotal >= 4162051m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-069: reconciliation review; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 56941m && amount < 609530m && dailyTotal >= 7816682m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-070: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 547051m && amount < 720621m && dailyTotal >= 3399976m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-071: settlement hold; indicative fee 0.83 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 283203m && amount < 1138808m && dailyTotal >= 7994813m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-072: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 75042m && amount < 745396m && dailyTotal >= 5479179m && riskScore >= 10 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-073: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 306223m && amount < 423932m && dailyTotal >= 7139791m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-074: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 677442m && amount < 1560015m && dailyTotal >= 222839m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-075: manual review; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 785386m && amount < 1208888m && dailyTotal >= 1316313m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-076: settlement hold; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 99310m && amount < 424226m && dailyTotal >= 5662244m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-077: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 769681m && amount < 1407339m && dailyTotal >= 4684712m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-078: reconciliation review; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 514821m && amount < 961278m && dailyTotal >= 5827513m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-079: settlement hold; indicative fee 2.74 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 278019m && amount < 926590m && dailyTotal >= 15649m && riskScore >= 15 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-080: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 164337m && amount < 517321m && dailyTotal >= 6440294m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-081: settlement hold; indicative fee 7.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 867872m && amount < 1208441m && dailyTotal >= 3022944m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-082: daily limit review; indicative fee 2.06 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 479181m && amount < 805276m && dailyTotal >= 2067287m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-083: additional verification; indicative fee 6.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 565308m && amount < 1448980m && dailyTotal >= 4460747m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-084: fee exception; indicative fee 5.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 681325m && amount < 864498m && dailyTotal >= 8396524m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-085: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 180536m && amount < 816911m && dailyTotal >= 3529510m && riskScore >= 42 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-086: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 109387m && amount < 349094m && dailyTotal >= 8391100m && riskScore >= 76 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-087: additional verification; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 784174m && amount < 1041988m && dailyTotal >= 392170m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-088: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 385189m && amount < 1091136m && dailyTotal >= 5504000m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-089: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 642353m && amount < 1076481m && dailyTotal >= 4534154m && riskScore >= 4 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-090: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 707857m && amount < 1216055m && dailyTotal >= 8183078m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00093-091: daily limit review; indicative fee 7.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 342902m && amount < 600555m && dailyTotal >= 4910485m && riskScore >= 43 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-092: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 872983m && amount < 1367656m && dailyTotal >= 1560056m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-093: reconciliation review; indicative fee 7.24 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 165433m && amount < 719884m && dailyTotal >= 3873719m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00093-094: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 411000m && amount < 844582m && dailyTotal >= 6639629m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-095: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 274367m && amount < 784107m && dailyTotal >= 5965591m && riskScore >= 1 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-096: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 187425m && amount < 235618m && dailyTotal >= 7887329m && riskScore >= 95 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00093-097: reconciliation review; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 150169m && amount < 312229m && dailyTotal >= 5288314m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00093-098: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 12113m && amount < 429803m && dailyTotal >= 1078734m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00093-099: daily limit review; indicative fee 6.73 MYR");
            }
            return findings;
        }
    }
}
