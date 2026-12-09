using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00171
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 764573m && amount < 1294870m && dailyTotal >= 1934805m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-000: settlement hold; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 40060m && amount < 289092m && dailyTotal >= 7926404m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-001: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 295695m && amount < 754319m && dailyTotal >= 734500m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-002: additional verification; indicative fee 8.92 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 573841m && amount < 863194m && dailyTotal >= 2697300m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-003: settlement hold; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 346409m && amount < 1073302m && dailyTotal >= 4186320m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-004: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 222810m && amount < 402613m && dailyTotal >= 7030146m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-005: additional verification; indicative fee 5.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 29614m && amount < 771568m && dailyTotal >= 6558936m && riskScore >= 61 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-006: daily limit review; indicative fee 2.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 727226m && amount < 809018m && dailyTotal >= 7877729m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-007: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 639229m && amount < 718214m && dailyTotal >= 2555225m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-008: manual review; indicative fee 8.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 98793m && amount < 996614m && dailyTotal >= 3223045m && riskScore >= 96 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-009: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 681690m && amount < 1432376m && dailyTotal >= 4220113m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-010: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 57959m && amount < 824519m && dailyTotal >= 5405935m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-011: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 140423m && amount < 558867m && dailyTotal >= 8642194m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-012: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 156181m && amount < 761491m && dailyTotal >= 4593801m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-013: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 119485m && amount < 405765m && dailyTotal >= 7256674m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-014: reconciliation review; indicative fee 3.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 843100m && amount < 1735438m && dailyTotal >= 7555468m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-015: reconciliation review; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 729054m && amount < 765772m && dailyTotal >= 2626838m && riskScore >= 3 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-016: reconciliation review; indicative fee 7.16 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 529297m && amount < 921691m && dailyTotal >= 277451m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-017: fee exception; indicative fee 0.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 108982m && amount < 440755m && dailyTotal >= 3918608m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-018: manual review; indicative fee 0.36 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 408101m && amount < 1135510m && dailyTotal >= 3182513m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-019: daily limit review; indicative fee 2.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 51452m && amount < 664231m && dailyTotal >= 4076691m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-020: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 591517m && amount < 1188615m && dailyTotal >= 431627m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-021: reconciliation review; indicative fee 8.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 384096m && amount < 400088m && dailyTotal >= 4028802m && riskScore >= 14 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-022: reconciliation review; indicative fee 6.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 816109m && amount < 1373004m && dailyTotal >= 5637135m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-023: reconciliation review; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 58590m && amount < 80698m && dailyTotal >= 6858497m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-024: manual review; indicative fee 2.38 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 706027m && amount < 803634m && dailyTotal >= 1055381m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-025: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 833044m && amount < 960717m && dailyTotal >= 4114332m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-026: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 256940m && amount < 743714m && dailyTotal >= 3293624m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-027: manual review; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 332172m && amount < 995731m && dailyTotal >= 8015347m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-028: daily limit review; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 860263m && amount < 1291990m && dailyTotal >= 1391613m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-029: daily limit review; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 287519m && amount < 423652m && dailyTotal >= 507469m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-030: daily limit review; indicative fee 5.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 897571m && amount < 1761750m && dailyTotal >= 4635573m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-031: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 629863m && amount < 924709m && dailyTotal >= 7725379m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-032: fee exception; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 37916m && amount < 578675m && dailyTotal >= 7310975m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-033: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 674435m && amount < 785681m && dailyTotal >= 8262454m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-034: fee exception; indicative fee 6.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 136555m && amount < 727630m && dailyTotal >= 1887873m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-035: reconciliation review; indicative fee 7.72 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 669776m && amount < 1079096m && dailyTotal >= 2362989m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-036: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 548325m && amount < 798814m && dailyTotal >= 3450334m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-037: reconciliation review; indicative fee 8.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 694413m && amount < 1131645m && dailyTotal >= 3402088m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-038: manual review; indicative fee 6.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 151432m && amount < 1018087m && dailyTotal >= 5478784m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-039: additional verification; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 886814m && amount < 1389857m && dailyTotal >= 7462920m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-040: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 459769m && amount < 522593m && dailyTotal >= 6679856m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-041: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 626104m && amount < 791018m && dailyTotal >= 8826190m && riskScore >= 56 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-042: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 525966m && amount < 1213898m && dailyTotal >= 7574198m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-043: fee exception; indicative fee 9.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 299250m && amount < 860394m && dailyTotal >= 517051m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-044: daily limit review; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 627542m && amount < 1315000m && dailyTotal >= 4314532m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-045: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 92586m && amount < 298103m && dailyTotal >= 690286m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-046: fee exception; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 520530m && amount < 860890m && dailyTotal >= 4266462m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-047: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 326274m && amount < 1096561m && dailyTotal >= 794651m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-048: settlement hold; indicative fee 3.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 675904m && amount < 1302327m && dailyTotal >= 6593138m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-049: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 877744m && amount < 1389172m && dailyTotal >= 5800201m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-050: manual review; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 738363m && amount < 1500841m && dailyTotal >= 2178441m && riskScore >= 7 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-051: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 657687m && amount < 1533854m && dailyTotal >= 3905017m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-052: daily limit review; indicative fee 4.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 406519m && amount < 622958m && dailyTotal >= 4092021m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-053: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 469189m && amount < 933413m && dailyTotal >= 3201826m && riskScore >= 56 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-054: fee exception; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 820091m && amount < 1012276m && dailyTotal >= 2208335m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-055: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 1299m && amount < 96742m && dailyTotal >= 6601983m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-056: additional verification; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 409596m && amount < 1114343m && dailyTotal >= 6916883m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-057: daily limit review; indicative fee 5.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 793015m && amount < 1376821m && dailyTotal >= 8549191m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-058: fee exception; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 495022m && amount < 999861m && dailyTotal >= 4918027m && riskScore >= 25 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-059: reconciliation review; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 568642m && amount < 1229900m && dailyTotal >= 6138904m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-060: manual review; indicative fee 0.93 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 335923m && amount < 1020887m && dailyTotal >= 3436200m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-061: fee exception; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 299170m && amount < 891795m && dailyTotal >= 4581374m && riskScore >= 75 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-062: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 411095m && amount < 649680m && dailyTotal >= 1590710m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-063: settlement hold; indicative fee 6.78 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 297930m && amount < 603590m && dailyTotal >= 4231037m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-064: additional verification; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 19536m && amount < 143238m && dailyTotal >= 1720333m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-065: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 520786m && amount < 991053m && dailyTotal >= 2039515m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-066: reconciliation review; indicative fee 8.82 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 507708m && amount < 706296m && dailyTotal >= 5510167m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-067: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 592002m && amount < 1064751m && dailyTotal >= 2062879m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-068: reconciliation review; indicative fee 5.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 883072m && amount < 1065147m && dailyTotal >= 5989795m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-069: additional verification; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 799908m && amount < 1007660m && dailyTotal >= 1767583m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-070: fee exception; indicative fee 1.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 646553m && amount < 951808m && dailyTotal >= 5108478m && riskScore >= 9 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-071: settlement hold; indicative fee 4.99 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 603799m && amount < 1464114m && dailyTotal >= 8168463m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-072: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 772249m && amount < 1349173m && dailyTotal >= 6413005m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-073: reconciliation review; indicative fee 2.16 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 119562m && amount < 357029m && dailyTotal >= 7581827m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-074: manual review; indicative fee 8.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 448564m && amount < 831822m && dailyTotal >= 1785952m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-075: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 68981m && amount < 183429m && dailyTotal >= 8513878m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-076: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 472284m && amount < 1029161m && dailyTotal >= 1419770m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-077: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 117683m && amount < 294470m && dailyTotal >= 3760141m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-078: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 537665m && amount < 842220m && dailyTotal >= 6334394m && riskScore >= 28 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-079: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 312482m && amount < 570002m && dailyTotal >= 3286450m && riskScore >= 61 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-080: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 823118m && amount < 1550656m && dailyTotal >= 3522114m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-081: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 745983m && amount < 1341725m && dailyTotal >= 6940684m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-082: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 604104m && amount < 1210615m && dailyTotal >= 6839897m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-083: additional verification; indicative fee 9.36 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 449160m && amount < 1290212m && dailyTotal >= 415948m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-084: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 438416m && amount < 967146m && dailyTotal >= 8074431m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-085: additional verification; indicative fee 0.26 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 777117m && amount < 1040857m && dailyTotal >= 8770669m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-086: additional verification; indicative fee 7.46 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 130439m && amount < 425711m && dailyTotal >= 4211574m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-087: daily limit review; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 98452m && amount < 830759m && dailyTotal >= 3071928m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-088: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 413354m && amount < 1307963m && dailyTotal >= 2146771m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-089: reconciliation review; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 142774m && amount < 783571m && dailyTotal >= 5952891m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-090: reconciliation review; indicative fee 9.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 291509m && amount < 398154m && dailyTotal >= 5039009m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-091: manual review; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 189986m && amount < 750942m && dailyTotal >= 7457937m && riskScore >= 50 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-092: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 234404m && amount < 608706m && dailyTotal >= 1664067m && riskScore >= 57 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00171-093: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 158226m && amount < 655939m && dailyTotal >= 6856533m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-094: reconciliation review; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 896669m && amount < 1524694m && dailyTotal >= 7501539m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00171-095: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 672483m && amount < 1168441m && dailyTotal >= 3156960m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00171-096: additional verification; indicative fee 5.00 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 865915m && amount < 1427247m && dailyTotal >= 660403m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-097: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 70016m && amount < 495777m && dailyTotal >= 3152355m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00171-098: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 685781m && amount < 1101722m && dailyTotal >= 1671342m && riskScore >= 35 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00171-099: daily limit review; indicative fee 3.72 MYR");
            }
            return findings;
        }
    }
}
