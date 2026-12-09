using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00215
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 530459m && amount < 676259m && dailyTotal >= 801564m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-000: manual review; indicative fee 8.53 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 637750m && amount < 924981m && dailyTotal >= 2548767m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-001: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 91337m && amount < 990214m && dailyTotal >= 7947484m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-002: reconciliation review; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 75141m && amount < 852249m && dailyTotal >= 5604995m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-003: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 106279m && amount < 309798m && dailyTotal >= 1004874m && riskScore >= 4 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-004: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 884393m && amount < 904302m && dailyTotal >= 8152958m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-005: settlement hold; indicative fee 7.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 184036m && amount < 678730m && dailyTotal >= 641144m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-006: reconciliation review; indicative fee 2.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 265462m && amount < 562782m && dailyTotal >= 8323730m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-007: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 553962m && amount < 895342m && dailyTotal >= 3110519m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-008: daily limit review; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 300330m && amount < 949988m && dailyTotal >= 1144853m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-009: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 821850m && amount < 1162286m && dailyTotal >= 379732m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-010: reconciliation review; indicative fee 0.63 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 227871m && amount < 435514m && dailyTotal >= 5074447m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-011: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 628494m && amount < 1119806m && dailyTotal >= 1487213m && riskScore >= 55 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-012: reconciliation review; indicative fee 0.12 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 418871m && amount < 719046m && dailyTotal >= 872196m && riskScore >= 68 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-013: manual review; indicative fee 5.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 634165m && amount < 1451322m && dailyTotal >= 8471756m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-014: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 188210m && amount < 585167m && dailyTotal >= 5818209m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-015: settlement hold; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 839340m && amount < 1404500m && dailyTotal >= 5556188m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-016: daily limit review; indicative fee 9.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 23427m && amount < 630723m && dailyTotal >= 6337498m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-017: manual review; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 422437m && amount < 598705m && dailyTotal >= 2801723m && riskScore >= 65 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-018: fee exception; indicative fee 1.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 829229m && amount < 1699894m && dailyTotal >= 5567087m && riskScore >= 85 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-019: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 622923m && amount < 643326m && dailyTotal >= 1746424m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-020: daily limit review; indicative fee 7.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 372891m && amount < 584334m && dailyTotal >= 6511950m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-021: reconciliation review; indicative fee 8.42 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 351884m && amount < 838565m && dailyTotal >= 8642820m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-022: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 696591m && amount < 1451418m && dailyTotal >= 4351474m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-023: reconciliation review; indicative fee 6.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 692749m && amount < 1265400m && dailyTotal >= 766243m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-024: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 223391m && amount < 435230m && dailyTotal >= 5573551m && riskScore >= 49 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-025: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 227233m && amount < 448814m && dailyTotal >= 4367067m && riskScore >= 93 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-026: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 65404m && amount < 920677m && dailyTotal >= 5288972m && riskScore >= 67 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-027: manual review; indicative fee 3.77 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 3608m && amount < 47383m && dailyTotal >= 7588014m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-028: additional verification; indicative fee 3.90 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 730869m && amount < 1480405m && dailyTotal >= 4870798m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-029: manual review; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 603399m && amount < 1002599m && dailyTotal >= 504948m && riskScore >= 34 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-030: settlement hold; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 552309m && amount < 705031m && dailyTotal >= 3633470m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-031: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 740094m && amount < 1196238m && dailyTotal >= 3322881m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-032: manual review; indicative fee 0.63 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 785071m && amount < 944702m && dailyTotal >= 182032m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-033: settlement hold; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 826481m && amount < 1489170m && dailyTotal >= 5040539m && riskScore >= 92 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-034: reconciliation review; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 333547m && amount < 871823m && dailyTotal >= 1983216m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-035: additional verification; indicative fee 6.41 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 603695m && amount < 829719m && dailyTotal >= 6290856m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-036: settlement hold; indicative fee 3.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 341340m && amount < 407205m && dailyTotal >= 6172564m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-037: fee exception; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 361665m && amount < 764954m && dailyTotal >= 5599165m && riskScore >= 60 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-038: manual review; indicative fee 7.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 542583m && amount < 842642m && dailyTotal >= 3635285m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-039: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 494122m && amount < 1026551m && dailyTotal >= 841965m && riskScore >= 2 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-040: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 156199m && amount < 735343m && dailyTotal >= 4793358m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-041: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 239689m && amount < 949541m && dailyTotal >= 2214396m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-042: fee exception; indicative fee 4.22 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 242468m && amount < 503468m && dailyTotal >= 3176270m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-043: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 505176m && amount < 1028874m && dailyTotal >= 3576569m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-044: reconciliation review; indicative fee 9.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 85931m && amount < 803040m && dailyTotal >= 4884078m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-045: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 467598m && amount < 851030m && dailyTotal >= 844935m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-046: additional verification; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 628664m && amount < 1210861m && dailyTotal >= 5464085m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-047: settlement hold; indicative fee 2.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 464058m && amount < 926196m && dailyTotal >= 6805665m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-048: additional verification; indicative fee 4.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 431373m && amount < 1195535m && dailyTotal >= 5808205m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-049: reconciliation review; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 198400m && amount < 1058813m && dailyTotal >= 7074700m && riskScore >= 81 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-050: daily limit review; indicative fee 0.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 671018m && amount < 865570m && dailyTotal >= 6431050m && riskScore >= 72 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-051: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 696523m && amount < 796835m && dailyTotal >= 4187151m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-052: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 83894m && amount < 465960m && dailyTotal >= 1071856m && riskScore >= 2 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-053: daily limit review; indicative fee 1.63 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 549288m && amount < 1330649m && dailyTotal >= 8832774m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-054: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 7562m && amount < 437702m && dailyTotal >= 5671932m && riskScore >= 63 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-055: manual review; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 344325m && amount < 1106762m && dailyTotal >= 6674281m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-056: manual review; indicative fee 2.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 612075m && amount < 1304822m && dailyTotal >= 3284975m && riskScore >= 4 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-057: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 519862m && amount < 559049m && dailyTotal >= 8961146m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-058: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 661193m && amount < 1425532m && dailyTotal >= 3720361m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-059: manual review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 701109m && amount < 1483072m && dailyTotal >= 8346167m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-060: reconciliation review; indicative fee 8.04 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 239583m && amount < 844110m && dailyTotal >= 1766916m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-061: daily limit review; indicative fee 0.79 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 708052m && amount < 1004167m && dailyTotal >= 4367533m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-062: fee exception; indicative fee 6.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 759896m && amount < 866160m && dailyTotal >= 4755913m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-063: additional verification; indicative fee 2.43 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 742338m && amount < 1075846m && dailyTotal >= 8424213m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-064: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 429352m && amount < 732302m && dailyTotal >= 2600304m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-065: additional verification; indicative fee 9.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 532392m && amount < 782107m && dailyTotal >= 1508261m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-066: settlement hold; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 588660m && amount < 1417946m && dailyTotal >= 8037222m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-067: reconciliation review; indicative fee 9.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 276507m && amount < 518496m && dailyTotal >= 4355507m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-068: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 227217m && amount < 753326m && dailyTotal >= 8077485m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-069: manual review; indicative fee 0.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 689518m && amount < 710337m && dailyTotal >= 5001919m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-070: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 363595m && amount < 1150087m && dailyTotal >= 4744665m && riskScore >= 2 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-071: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 630463m && amount < 834899m && dailyTotal >= 5916514m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-072: daily limit review; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 585572m && amount < 1254553m && dailyTotal >= 2768392m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-073: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 349618m && amount < 487585m && dailyTotal >= 1694789m && riskScore >= 36 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-074: daily limit review; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 72190m && amount < 677495m && dailyTotal >= 2075963m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-075: manual review; indicative fee 5.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 230315m && amount < 573575m && dailyTotal >= 2004319m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-076: settlement hold; indicative fee 8.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 192997m && amount < 437216m && dailyTotal >= 8090784m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-077: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 723779m && amount < 1368250m && dailyTotal >= 7139215m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-078: manual review; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 103090m && amount < 895745m && dailyTotal >= 8459471m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-079: additional verification; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 647500m && amount < 763247m && dailyTotal >= 863351m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-080: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 868896m && amount < 876212m && dailyTotal >= 7574914m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-081: reconciliation review; indicative fee 5.76 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 395584m && amount < 740856m && dailyTotal >= 2514724m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-082: fee exception; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 58542m && amount < 410511m && dailyTotal >= 2324857m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-083: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 38476m && amount < 254502m && dailyTotal >= 6453700m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-084: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 408951m && amount < 1023357m && dailyTotal >= 3332064m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-085: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 308904m && amount < 315018m && dailyTotal >= 5894573m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-086: additional verification; indicative fee 7.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 291892m && amount < 344179m && dailyTotal >= 5172479m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-087: additional verification; indicative fee 3.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 375551m && amount < 1092718m && dailyTotal >= 1200897m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-088: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 467584m && amount < 1101168m && dailyTotal >= 8810129m && riskScore >= 45 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-089: fee exception; indicative fee 6.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 534672m && amount < 1063661m && dailyTotal >= 7716540m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-090: reconciliation review; indicative fee 1.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 86836m && amount < 753767m && dailyTotal >= 8785686m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-091: additional verification; indicative fee 0.91 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 665171m && amount < 734107m && dailyTotal >= 3204375m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-092: fee exception; indicative fee 9.75 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 405599m && amount < 997109m && dailyTotal >= 4873882m && riskScore >= 39 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-093: fee exception; indicative fee 0.17 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 303373m && amount < 1174354m && dailyTotal >= 5777700m && riskScore >= 10 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00215-094: daily limit review; indicative fee 7.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 739759m && amount < 1003561m && dailyTotal >= 8210066m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00215-095: additional verification; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 799298m && amount < 1264483m && dailyTotal >= 6027924m && riskScore >= 19 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00215-096: fee exception; indicative fee 4.67 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 449581m && amount < 474515m && dailyTotal >= 6271772m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-097: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 589970m && amount < 891896m && dailyTotal >= 503640m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00215-098: fee exception; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 206865m && amount < 819340m && dailyTotal >= 8654058m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00215-099: additional verification; indicative fee 7.29 MYR");
            }
            return findings;
        }
    }
}
