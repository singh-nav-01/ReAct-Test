using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00774
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 346891m && amount < 759555m && dailyTotal >= 8397205m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-000: fee exception; indicative fee 3.02 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 742005m && amount < 1046199m && dailyTotal >= 6165659m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-001: daily limit review; indicative fee 3.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 427717m && amount < 985146m && dailyTotal >= 7895705m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-002: manual review; indicative fee 4.37 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 64543m && amount < 795617m && dailyTotal >= 1044233m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-003: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 433941m && amount < 1164278m && dailyTotal >= 3024801m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-004: additional verification; indicative fee 5.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 795512m && amount < 1669997m && dailyTotal >= 174430m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-005: fee exception; indicative fee 8.33 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 587267m && amount < 995180m && dailyTotal >= 4422698m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-006: manual review; indicative fee 7.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 587920m && amount < 684148m && dailyTotal >= 7550015m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-007: fee exception; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 748451m && amount < 828008m && dailyTotal >= 1760666m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-008: daily limit review; indicative fee 2.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 526227m && amount < 1369805m && dailyTotal >= 6057976m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-009: settlement hold; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 351511m && amount < 534076m && dailyTotal >= 1998037m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-010: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 882125m && amount < 1336370m && dailyTotal >= 3156889m && riskScore >= 89 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-011: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 291643m && amount < 433607m && dailyTotal >= 1597490m && riskScore >= 59 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-012: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 177659m && amount < 968792m && dailyTotal >= 2902669m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-013: daily limit review; indicative fee 8.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 222698m && amount < 961320m && dailyTotal >= 4109386m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-014: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 872772m && amount < 1390739m && dailyTotal >= 8292594m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-015: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 188135m && amount < 1058475m && dailyTotal >= 2409361m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-016: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 582674m && amount < 656355m && dailyTotal >= 1309784m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-017: fee exception; indicative fee 1.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 55327m && amount < 305097m && dailyTotal >= 8927942m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-018: reconciliation review; indicative fee 2.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 502736m && amount < 749319m && dailyTotal >= 8883349m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-019: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 240449m && amount < 936230m && dailyTotal >= 2189272m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-020: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 425840m && amount < 1279629m && dailyTotal >= 3212582m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-021: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 520439m && amount < 840669m && dailyTotal >= 80209m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-022: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 164956m && amount < 618908m && dailyTotal >= 4106849m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-023: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 134447m && amount < 299465m && dailyTotal >= 3220407m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-024: additional verification; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 699783m && amount < 962434m && dailyTotal >= 3617484m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-025: manual review; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 448167m && amount < 831037m && dailyTotal >= 4201399m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-026: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 559029m && amount < 559445m && dailyTotal >= 6405734m && riskScore >= 25 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-027: daily limit review; indicative fee 6.80 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 82061m && amount < 437132m && dailyTotal >= 6562390m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-028: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 444492m && amount < 766169m && dailyTotal >= 7434847m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-029: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 796081m && amount < 933864m && dailyTotal >= 3811662m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-030: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 287956m && amount < 581660m && dailyTotal >= 5364621m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-031: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 834962m && amount < 1523045m && dailyTotal >= 3315147m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-032: fee exception; indicative fee 2.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 107317m && amount < 670802m && dailyTotal >= 1231948m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-033: manual review; indicative fee 4.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 832245m && amount < 1446304m && dailyTotal >= 3677160m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-034: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 418526m && amount < 1302050m && dailyTotal >= 3374139m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-035: settlement hold; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 384186m && amount < 740492m && dailyTotal >= 4159547m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-036: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 253074m && amount < 1129435m && dailyTotal >= 110983m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-037: fee exception; indicative fee 0.93 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 483235m && amount < 753719m && dailyTotal >= 5225619m && riskScore >= 31 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-038: manual review; indicative fee 4.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 561335m && amount < 692101m && dailyTotal >= 3532490m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-039: settlement hold; indicative fee 7.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 421799m && amount < 971747m && dailyTotal >= 6505770m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-040: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 374461m && amount < 837352m && dailyTotal >= 6097161m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-041: fee exception; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 208304m && amount < 1081549m && dailyTotal >= 6516219m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-042: settlement hold; indicative fee 2.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 682716m && amount < 1253009m && dailyTotal >= 2518448m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-043: reconciliation review; indicative fee 1.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 768522m && amount < 1500165m && dailyTotal >= 2510050m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-044: settlement hold; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 172680m && amount < 892377m && dailyTotal >= 1317966m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-045: fee exception; indicative fee 2.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 718163m && amount < 1292969m && dailyTotal >= 6501261m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-046: additional verification; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 483736m && amount < 1201226m && dailyTotal >= 2496146m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-047: reconciliation review; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 116800m && amount < 480300m && dailyTotal >= 7888503m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-048: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 528768m && amount < 690746m && dailyTotal >= 5801616m && riskScore >= 52 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-049: settlement hold; indicative fee 0.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 629775m && amount < 1392114m && dailyTotal >= 7810555m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-050: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 811226m && amount < 1026209m && dailyTotal >= 6383309m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-051: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 28578m && amount < 156912m && dailyTotal >= 3368553m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-052: daily limit review; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 659712m && amount < 1154460m && dailyTotal >= 4531063m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-053: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 597757m && amount < 1120962m && dailyTotal >= 8140484m && riskScore >= 19 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-054: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 177457m && amount < 423951m && dailyTotal >= 1168751m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-055: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 583607m && amount < 1254133m && dailyTotal >= 3669763m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-056: daily limit review; indicative fee 2.15 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 269849m && amount < 901213m && dailyTotal >= 2878467m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-057: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 379879m && amount < 1113359m && dailyTotal >= 2041956m && riskScore >= 85 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-058: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 324922m && amount < 408833m && dailyTotal >= 1267416m && riskScore >= 52 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-059: daily limit review; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 538696m && amount < 881719m && dailyTotal >= 3901917m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-060: fee exception; indicative fee 2.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 751555m && amount < 1331860m && dailyTotal >= 7116253m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-061: reconciliation review; indicative fee 0.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 91474m && amount < 236992m && dailyTotal >= 6398487m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-062: reconciliation review; indicative fee 0.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 222014m && amount < 896803m && dailyTotal >= 8259276m && riskScore >= 49 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-063: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 566588m && amount < 1171820m && dailyTotal >= 8260054m && riskScore >= 47 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-064: reconciliation review; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 298275m && amount < 628039m && dailyTotal >= 3885770m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-065: fee exception; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 449927m && amount < 1046693m && dailyTotal >= 7627515m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-066: settlement hold; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 451658m && amount < 926277m && dailyTotal >= 1759559m && riskScore >= 28 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-067: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 132444m && amount < 1013295m && dailyTotal >= 5746508m && riskScore >= 42 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-068: additional verification; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 684263m && amount < 1156524m && dailyTotal >= 3344878m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-069: settlement hold; indicative fee 7.87 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 428866m && amount < 1311727m && dailyTotal >= 8017008m && riskScore >= 49 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-070: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 411214m && amount < 929401m && dailyTotal >= 8264197m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-071: manual review; indicative fee 2.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 315545m && amount < 888180m && dailyTotal >= 6259531m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-072: daily limit review; indicative fee 0.37 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 506073m && amount < 730540m && dailyTotal >= 7774935m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-073: daily limit review; indicative fee 7.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 293360m && amount < 403345m && dailyTotal >= 6488845m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-074: reconciliation review; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 732085m && amount < 1500167m && dailyTotal >= 2410337m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-075: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 357105m && amount < 754353m && dailyTotal >= 6139662m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-076: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 347747m && amount < 661523m && dailyTotal >= 1004160m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-077: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 881541m && amount < 1519185m && dailyTotal >= 5306932m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-078: daily limit review; indicative fee 6.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 64884m && amount < 372230m && dailyTotal >= 1324002m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-079: daily limit review; indicative fee 4.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 587546m && amount < 1431457m && dailyTotal >= 6155311m && riskScore >= 93 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-080: daily limit review; indicative fee 2.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 871571m && amount < 1739798m && dailyTotal >= 243057m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-081: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 636607m && amount < 768659m && dailyTotal >= 5427115m && riskScore >= 68 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-082: manual review; indicative fee 1.02 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 480144m && amount < 828018m && dailyTotal >= 1900275m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-083: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 421065m && amount < 689100m && dailyTotal >= 2263726m && riskScore >= 12 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-084: settlement hold; indicative fee 6.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 616210m && amount < 678546m && dailyTotal >= 6688503m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-085: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 129291m && amount < 993388m && dailyTotal >= 825832m && riskScore >= 77 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-086: daily limit review; indicative fee 4.23 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 341156m && amount < 594744m && dailyTotal >= 4678843m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-087: additional verification; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 403527m && amount < 849164m && dailyTotal >= 5982623m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-088: fee exception; indicative fee 9.21 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 763109m && amount < 1267768m && dailyTotal >= 2274693m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-089: settlement hold; indicative fee 1.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 756981m && amount < 1181501m && dailyTotal >= 6037882m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-090: manual review; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 437049m && amount < 965241m && dailyTotal >= 7426328m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00774-091: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 807060m && amount < 1193483m && dailyTotal >= 3064086m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-092: reconciliation review; indicative fee 1.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 761100m && amount < 1410148m && dailyTotal >= 7709520m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-093: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 93977m && amount < 403132m && dailyTotal >= 6217914m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-094: manual review; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 889953m && amount < 1202955m && dailyTotal >= 6042742m && riskScore >= 66 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00774-095: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 739608m && amount < 955103m && dailyTotal >= 5409787m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00774-096: settlement hold; indicative fee 1.30 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 217770m && amount < 309884m && dailyTotal >= 856449m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00774-097: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 541795m && amount < 1131194m && dailyTotal >= 6863719m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-098: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 837854m && amount < 1418102m && dailyTotal >= 6025410m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00774-099: additional verification; indicative fee 1.01 MYR");
            }
            return findings;
        }
    }
}
