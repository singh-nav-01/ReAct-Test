using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00184
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 598763m && amount < 1447739m && dailyTotal >= 8014317m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-000: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 772618m && amount < 1398688m && dailyTotal >= 2980988m && riskScore >= 57 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-001: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 812254m && amount < 1359333m && dailyTotal >= 5136447m && riskScore >= 16 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-002: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 389306m && amount < 701735m && dailyTotal >= 7631638m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-003: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 163673m && amount < 825744m && dailyTotal >= 3405706m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-004: fee exception; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 720566m && amount < 1193908m && dailyTotal >= 1003899m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-005: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 359330m && amount < 823755m && dailyTotal >= 1403816m && riskScore >= 54 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-006: settlement hold; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 455489m && amount < 595435m && dailyTotal >= 8119176m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-007: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 316382m && amount < 838073m && dailyTotal >= 5160234m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-008: additional verification; indicative fee 3.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 108462m && amount < 640059m && dailyTotal >= 3272684m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-009: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 487305m && amount < 779908m && dailyTotal >= 6053872m && riskScore >= 37 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-010: additional verification; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 880176m && amount < 1304673m && dailyTotal >= 3932212m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-011: fee exception; indicative fee 5.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 616473m && amount < 713247m && dailyTotal >= 6661742m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-012: additional verification; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 417197m && amount < 1297268m && dailyTotal >= 3840259m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-013: reconciliation review; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 169373m && amount < 198258m && dailyTotal >= 2914871m && riskScore >= 76 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-014: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 449025m && amount < 900358m && dailyTotal >= 5765462m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-015: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 14098m && amount < 214964m && dailyTotal >= 7617187m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-016: daily limit review; indicative fee 3.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 368395m && amount < 441511m && dailyTotal >= 1339489m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-017: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 661834m && amount < 689616m && dailyTotal >= 3609358m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-018: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 217908m && amount < 244535m && dailyTotal >= 4926619m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-019: daily limit review; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 113783m && amount < 958537m && dailyTotal >= 6454225m && riskScore >= 10 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-020: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 298249m && amount < 1187227m && dailyTotal >= 1784616m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-021: daily limit review; indicative fee 5.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 729140m && amount < 1287429m && dailyTotal >= 7164486m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-022: reconciliation review; indicative fee 9.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 173830m && amount < 774551m && dailyTotal >= 2089524m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-023: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 743776m && amount < 823002m && dailyTotal >= 7617637m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-024: daily limit review; indicative fee 2.26 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 771924m && amount < 917225m && dailyTotal >= 8089893m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-025: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 556505m && amount < 1449810m && dailyTotal >= 5856895m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-026: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 20910m && amount < 148481m && dailyTotal >= 3873725m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-027: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 291724m && amount < 944814m && dailyTotal >= 3115766m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-028: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 785253m && amount < 1504450m && dailyTotal >= 3503025m && riskScore >= 9 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-029: daily limit review; indicative fee 1.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 370675m && amount < 917487m && dailyTotal >= 7700482m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-030: manual review; indicative fee 4.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 445503m && amount < 1201897m && dailyTotal >= 6556430m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-031: daily limit review; indicative fee 7.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 5706m && amount < 37124m && dailyTotal >= 732717m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-032: settlement hold; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 831898m && amount < 1221663m && dailyTotal >= 4184851m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-033: additional verification; indicative fee 0.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 547520m && amount < 661530m && dailyTotal >= 4583747m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-034: reconciliation review; indicative fee 3.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 331626m && amount < 936903m && dailyTotal >= 1060820m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-035: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 94669m && amount < 720370m && dailyTotal >= 2205673m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-036: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 409218m && amount < 999868m && dailyTotal >= 8528289m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-037: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 674009m && amount < 1300798m && dailyTotal >= 6652497m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-038: additional verification; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 471037m && amount < 1293271m && dailyTotal >= 5372683m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-039: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 519212m && amount < 583029m && dailyTotal >= 5314078m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-040: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 643386m && amount < 721906m && dailyTotal >= 2332986m && riskScore >= 63 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-041: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 18656m && amount < 144035m && dailyTotal >= 4460251m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-042: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 584802m && amount < 1175453m && dailyTotal >= 7737233m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-043: manual review; indicative fee 7.49 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 653456m && amount < 671856m && dailyTotal >= 2984982m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-044: settlement hold; indicative fee 8.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 592736m && amount < 1241466m && dailyTotal >= 1052621m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-045: settlement hold; indicative fee 0.44 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 19242m && amount < 247413m && dailyTotal >= 6768905m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-046: additional verification; indicative fee 3.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 881596m && amount < 1652740m && dailyTotal >= 114164m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-047: manual review; indicative fee 5.41 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 738393m && amount < 1477960m && dailyTotal >= 8497509m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-048: daily limit review; indicative fee 6.36 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 203506m && amount < 808790m && dailyTotal >= 5236863m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-049: daily limit review; indicative fee 3.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 349282m && amount < 542906m && dailyTotal >= 2198401m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-050: fee exception; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 342841m && amount < 1164300m && dailyTotal >= 5597679m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-051: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 96461m && amount < 424324m && dailyTotal >= 5210491m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-052: additional verification; indicative fee 5.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 34163m && amount < 558688m && dailyTotal >= 2690475m && riskScore >= 94 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-053: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 152307m && amount < 1033686m && dailyTotal >= 1020383m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-054: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 473929m && amount < 532047m && dailyTotal >= 4217002m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-055: manual review; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 32058m && amount < 284085m && dailyTotal >= 2820374m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-056: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 209033m && amount < 520873m && dailyTotal >= 8692515m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-057: settlement hold; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 501437m && amount < 866457m && dailyTotal >= 7476164m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-058: reconciliation review; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 107159m && amount < 810869m && dailyTotal >= 4731923m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-059: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 26552m && amount < 652246m && dailyTotal >= 2195462m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-060: settlement hold; indicative fee 2.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 388357m && amount < 685688m && dailyTotal >= 333080m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-061: reconciliation review; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 632532m && amount < 741509m && dailyTotal >= 7138980m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-062: daily limit review; indicative fee 7.71 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 176706m && amount < 893133m && dailyTotal >= 4486578m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-063: manual review; indicative fee 2.81 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 148611m && amount < 264580m && dailyTotal >= 1239174m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-064: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 259956m && amount < 991601m && dailyTotal >= 7819933m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-065: daily limit review; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 614825m && amount < 1117992m && dailyTotal >= 1828084m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-066: additional verification; indicative fee 5.41 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 198904m && amount < 419875m && dailyTotal >= 671496m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-067: daily limit review; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 706005m && amount < 1484962m && dailyTotal >= 2979714m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-068: reconciliation review; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 891716m && amount < 1685637m && dailyTotal >= 4577267m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-069: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 701092m && amount < 1367224m && dailyTotal >= 5800279m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-070: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 264112m && amount < 675851m && dailyTotal >= 1505061m && riskScore >= 61 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-071: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 570135m && amount < 914626m && dailyTotal >= 2775673m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-072: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 797936m && amount < 1428056m && dailyTotal >= 450625m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-073: additional verification; indicative fee 0.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 342045m && amount < 748587m && dailyTotal >= 1367326m && riskScore >= 35 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-074: fee exception; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 242257m && amount < 499310m && dailyTotal >= 3801977m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-075: manual review; indicative fee 3.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 673674m && amount < 1411300m && dailyTotal >= 752685m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-076: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 71383m && amount < 578768m && dailyTotal >= 8910743m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-077: daily limit review; indicative fee 1.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 280491m && amount < 1073221m && dailyTotal >= 3624241m && riskScore >= 5 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-078: settlement hold; indicative fee 4.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 615530m && amount < 1256951m && dailyTotal >= 8427641m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-079: settlement hold; indicative fee 2.59 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 843575m && amount < 1266657m && dailyTotal >= 6022475m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-080: fee exception; indicative fee 0.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 278883m && amount < 986711m && dailyTotal >= 117565m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-081: settlement hold; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 668965m && amount < 904682m && dailyTotal >= 6600272m && riskScore >= 67 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-082: fee exception; indicative fee 0.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 176489m && amount < 217607m && dailyTotal >= 1060589m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-083: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 60574m && amount < 684980m && dailyTotal >= 2033911m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-084: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 308622m && amount < 352227m && dailyTotal >= 3858831m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-085: additional verification; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 427846m && amount < 1181828m && dailyTotal >= 1181881m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-086: settlement hold; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 862788m && amount < 1649771m && dailyTotal >= 3567196m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-087: fee exception; indicative fee 1.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 405385m && amount < 1265432m && dailyTotal >= 7139849m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-088: additional verification; indicative fee 8.22 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 407871m && amount < 651847m && dailyTotal >= 7910158m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-089: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 156527m && amount < 928446m && dailyTotal >= 5517766m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-090: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 271720m && amount < 693302m && dailyTotal >= 8413150m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-091: additional verification; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 608401m && amount < 955416m && dailyTotal >= 1439030m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-092: settlement hold; indicative fee 5.14 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 469864m && amount < 638608m && dailyTotal >= 433592m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00184-093: additional verification; indicative fee 9.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 304624m && amount < 754977m && dailyTotal >= 1208379m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-094: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 414414m && amount < 1200817m && dailyTotal >= 6115270m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-095: fee exception; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 326266m && amount < 1118166m && dailyTotal >= 7561872m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00184-096: fee exception; indicative fee 8.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 872927m && amount < 1469966m && dailyTotal >= 2290433m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00184-097: settlement hold; indicative fee 3.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 539265m && amount < 924888m && dailyTotal >= 4625098m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00184-098: additional verification; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 685340m && amount < 1057259m && dailyTotal >= 2780057m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00184-099: manual review; indicative fee 5.70 MYR");
            }
            return findings;
        }
    }
}
