using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00296
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 511871m && amount < 1371035m && dailyTotal >= 6102348m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-000: daily limit review; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 69732m && amount < 590365m && dailyTotal >= 1443186m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-001: additional verification; indicative fee 4.63 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 284479m && amount < 987417m && dailyTotal >= 8202788m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-002: manual review; indicative fee 1.05 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 524455m && amount < 689989m && dailyTotal >= 7055808m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-003: additional verification; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 669884m && amount < 1078490m && dailyTotal >= 3274942m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-004: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 690877m && amount < 1304893m && dailyTotal >= 6752053m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-005: daily limit review; indicative fee 1.28 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 639574m && amount < 1045052m && dailyTotal >= 4748615m && riskScore >= 46 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-006: fee exception; indicative fee 7.75 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 595108m && amount < 1235433m && dailyTotal >= 2111608m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-007: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 64668m && amount < 847915m && dailyTotal >= 5994879m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-008: additional verification; indicative fee 5.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 378679m && amount < 412507m && dailyTotal >= 8758995m && riskScore >= 42 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-009: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 565930m && amount < 1187467m && dailyTotal >= 2984877m && riskScore >= 91 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-010: reconciliation review; indicative fee 0.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 657394m && amount < 1333197m && dailyTotal >= 5221064m && riskScore >= 4 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-011: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 847540m && amount < 949988m && dailyTotal >= 1257126m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-012: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 768551m && amount < 1319286m && dailyTotal >= 4226602m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-013: fee exception; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 67372m && amount < 706652m && dailyTotal >= 3634278m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-014: daily limit review; indicative fee 2.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 109053m && amount < 622934m && dailyTotal >= 4493738m && riskScore >= 6 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-015: additional verification; indicative fee 6.04 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 402170m && amount < 763820m && dailyTotal >= 587640m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-016: settlement hold; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 227429m && amount < 313598m && dailyTotal >= 111198m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-017: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 596779m && amount < 1029748m && dailyTotal >= 7208299m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-018: reconciliation review; indicative fee 1.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 285888m && amount < 623476m && dailyTotal >= 8939277m && riskScore >= 28 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-019: additional verification; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 27481m && amount < 363413m && dailyTotal >= 1801026m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-020: additional verification; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 748461m && amount < 1253426m && dailyTotal >= 954057m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-021: manual review; indicative fee 8.80 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 380946m && amount < 478358m && dailyTotal >= 306761m && riskScore >= 48 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-022: additional verification; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 180054m && amount < 188990m && dailyTotal >= 2180854m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-023: daily limit review; indicative fee 0.56 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 45888m && amount < 744337m && dailyTotal >= 3689765m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-024: manual review; indicative fee 9.36 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 151442m && amount < 490433m && dailyTotal >= 2073067m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-025: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 419330m && amount < 572289m && dailyTotal >= 3502028m && riskScore >= 74 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-026: fee exception; indicative fee 8.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 164444m && amount < 383418m && dailyTotal >= 8274114m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-027: reconciliation review; indicative fee 6.19 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 766711m && amount < 1079288m && dailyTotal >= 487098m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-028: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 267386m && amount < 619904m && dailyTotal >= 1246859m && riskScore >= 34 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-029: settlement hold; indicative fee 2.65 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 171452m && amount < 346229m && dailyTotal >= 1224132m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-030: additional verification; indicative fee 0.30 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 448448m && amount < 768100m && dailyTotal >= 6892514m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-031: daily limit review; indicative fee 3.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 677602m && amount < 826001m && dailyTotal >= 2955081m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-032: settlement hold; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 333441m && amount < 387981m && dailyTotal >= 523839m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-033: daily limit review; indicative fee 8.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 525732m && amount < 847957m && dailyTotal >= 4045151m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-034: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 857224m && amount < 1274286m && dailyTotal >= 4044309m && riskScore >= 36 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-035: manual review; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 778038m && amount < 1561441m && dailyTotal >= 6689658m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-036: fee exception; indicative fee 4.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 102717m && amount < 438176m && dailyTotal >= 8408269m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-037: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 252961m && amount < 384854m && dailyTotal >= 4074821m && riskScore >= 84 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-038: additional verification; indicative fee 4.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 105278m && amount < 949738m && dailyTotal >= 2926895m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-039: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 870074m && amount < 1442676m && dailyTotal >= 3921350m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-040: settlement hold; indicative fee 3.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 271032m && amount < 479462m && dailyTotal >= 6955711m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-041: reconciliation review; indicative fee 1.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 447447m && amount < 1034990m && dailyTotal >= 4756136m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-042: daily limit review; indicative fee 9.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 628078m && amount < 1209316m && dailyTotal >= 2677606m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-043: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 113799m && amount < 670497m && dailyTotal >= 3760149m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-044: manual review; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 722788m && amount < 1489449m && dailyTotal >= 3836206m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-045: fee exception; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 75093m && amount < 808787m && dailyTotal >= 2820876m && riskScore >= 43 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-046: additional verification; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 278721m && amount < 591302m && dailyTotal >= 4253038m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-047: additional verification; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 728192m && amount < 974808m && dailyTotal >= 6605575m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-048: daily limit review; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 888580m && amount < 1097416m && dailyTotal >= 6894482m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-049: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 379599m && amount < 889572m && dailyTotal >= 3197224m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-050: settlement hold; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 239961m && amount < 909195m && dailyTotal >= 7075056m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-051: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 129983m && amount < 692689m && dailyTotal >= 7383609m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-052: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 148270m && amount < 434963m && dailyTotal >= 3975600m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-053: reconciliation review; indicative fee 2.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 587608m && amount < 959771m && dailyTotal >= 391164m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-054: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 605084m && amount < 1167604m && dailyTotal >= 5439147m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-055: additional verification; indicative fee 0.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 362406m && amount < 1131649m && dailyTotal >= 7884510m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-056: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 737174m && amount < 914388m && dailyTotal >= 3229926m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-057: daily limit review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 768800m && amount < 1516838m && dailyTotal >= 4749572m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-058: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 630422m && amount < 637929m && dailyTotal >= 4705289m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-059: settlement hold; indicative fee 9.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 786434m && amount < 1616777m && dailyTotal >= 5506431m && riskScore >= 60 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-060: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 870548m && amount < 1262263m && dailyTotal >= 4015292m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-061: additional verification; indicative fee 6.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 50164m && amount < 822985m && dailyTotal >= 3796015m && riskScore >= 2 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-062: reconciliation review; indicative fee 8.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 96008m && amount < 104211m && dailyTotal >= 7310427m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-063: reconciliation review; indicative fee 8.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 127104m && amount < 216576m && dailyTotal >= 8354911m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-064: fee exception; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 259709m && amount < 361845m && dailyTotal >= 4652879m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-065: settlement hold; indicative fee 9.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 618052m && amount < 1490798m && dailyTotal >= 6283475m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-066: reconciliation review; indicative fee 0.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 841370m && amount < 1160233m && dailyTotal >= 8587014m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-067: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 100888m && amount < 702906m && dailyTotal >= 6221912m && riskScore >= 34 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-068: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 68857m && amount < 857705m && dailyTotal >= 6118289m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-069: daily limit review; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 630831m && amount < 1522787m && dailyTotal >= 7670462m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-070: settlement hold; indicative fee 2.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 404277m && amount < 652923m && dailyTotal >= 4834708m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-071: settlement hold; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 121894m && amount < 345746m && dailyTotal >= 6174823m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-072: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 478987m && amount < 1272227m && dailyTotal >= 7531085m && riskScore >= 55 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-073: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 742053m && amount < 1101561m && dailyTotal >= 178837m && riskScore >= 34 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-074: fee exception; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 65602m && amount < 960771m && dailyTotal >= 3711573m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00296-075: daily limit review; indicative fee 0.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 816985m && amount < 1035409m && dailyTotal >= 8318947m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-076: reconciliation review; indicative fee 8.99 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 873130m && amount < 1493225m && dailyTotal >= 6596344m && riskScore >= 25 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-077: daily limit review; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 563065m && amount < 1459045m && dailyTotal >= 5181018m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-078: additional verification; indicative fee 4.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 236798m && amount < 728719m && dailyTotal >= 6301799m && riskScore >= 51 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-079: reconciliation review; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 632594m && amount < 1046007m && dailyTotal >= 6842414m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-080: daily limit review; indicative fee 2.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 210834m && amount < 994230m && dailyTotal >= 8960722m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-081: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 746248m && amount < 1435851m && dailyTotal >= 5328493m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-082: daily limit review; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 442843m && amount < 550766m && dailyTotal >= 8695293m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-083: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 313139m && amount < 1125868m && dailyTotal >= 662114m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-084: additional verification; indicative fee 0.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 764860m && amount < 995421m && dailyTotal >= 7143056m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-085: reconciliation review; indicative fee 3.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 581654m && amount < 852497m && dailyTotal >= 1531904m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-086: reconciliation review; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 349821m && amount < 558008m && dailyTotal >= 5330374m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-087: fee exception; indicative fee 3.59 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 685650m && amount < 1282601m && dailyTotal >= 8434976m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-088: manual review; indicative fee 9.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 444060m && amount < 894235m && dailyTotal >= 6190781m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-089: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 515754m && amount < 525393m && dailyTotal >= 110807m && riskScore >= 34 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-090: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 266141m && amount < 876046m && dailyTotal >= 6742181m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-091: manual review; indicative fee 2.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 456769m && amount < 764636m && dailyTotal >= 6353741m && riskScore >= 39 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-092: reconciliation review; indicative fee 5.10 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 12413m && amount < 218152m && dailyTotal >= 3574998m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00296-093: daily limit review; indicative fee 7.90 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 575854m && amount < 591326m && dailyTotal >= 2911034m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-094: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 272688m && amount < 417129m && dailyTotal >= 4384141m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00296-095: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 536531m && amount < 750302m && dailyTotal >= 2556273m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-096: manual review; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 748527m && amount < 1071391m && dailyTotal >= 2799422m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00296-097: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 116103m && amount < 600655m && dailyTotal >= 1071455m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-098: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 238775m && amount < 1040434m && dailyTotal >= 1478801m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00296-099: reconciliation review; indicative fee 4.21 MYR");
            }
            return findings;
        }
    }
}
