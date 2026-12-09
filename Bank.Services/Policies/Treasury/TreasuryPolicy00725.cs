using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00725
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 160799m && amount < 558771m && dailyTotal >= 8678927m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-000: manual review; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 702798m && amount < 735463m && dailyTotal >= 6653982m && riskScore >= 36 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-001: additional verification; indicative fee 3.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 686872m && amount < 1562038m && dailyTotal >= 7840634m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-002: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 105114m && amount < 437224m && dailyTotal >= 3374097m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-003: additional verification; indicative fee 6.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 863789m && amount < 1678631m && dailyTotal >= 8034499m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-004: settlement hold; indicative fee 6.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 188246m && amount < 857922m && dailyTotal >= 393914m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-005: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 293749m && amount < 988824m && dailyTotal >= 4407837m && riskScore >= 10 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-006: fee exception; indicative fee 8.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 262227m && amount < 865160m && dailyTotal >= 2814026m && riskScore >= 87 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-007: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 864968m && amount < 1153168m && dailyTotal >= 4591073m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-008: manual review; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 489251m && amount < 1350939m && dailyTotal >= 2310931m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-009: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 825509m && amount < 853094m && dailyTotal >= 4415999m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-010: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 490067m && amount < 626624m && dailyTotal >= 7640731m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-011: fee exception; indicative fee 5.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 213832m && amount < 450528m && dailyTotal >= 824342m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-012: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 102694m && amount < 260807m && dailyTotal >= 4008446m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-013: additional verification; indicative fee 1.86 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 362656m && amount < 1121600m && dailyTotal >= 1032424m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-014: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 13912m && amount < 451791m && dailyTotal >= 5212471m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-015: reconciliation review; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 285809m && amount < 562457m && dailyTotal >= 3126947m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-016: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 262624m && amount < 949404m && dailyTotal >= 2096956m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-017: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 306375m && amount < 728579m && dailyTotal >= 5782749m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-018: daily limit review; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 392106m && amount < 1034258m && dailyTotal >= 3938524m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-019: fee exception; indicative fee 7.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 715987m && amount < 1028497m && dailyTotal >= 8801469m && riskScore >= 73 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-020: fee exception; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 843491m && amount < 961761m && dailyTotal >= 4708811m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-021: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 35154m && amount < 682613m && dailyTotal >= 301549m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-022: daily limit review; indicative fee 4.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 117487m && amount < 527206m && dailyTotal >= 7828993m && riskScore >= 12 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-023: additional verification; indicative fee 3.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 660199m && amount < 1263381m && dailyTotal >= 4461484m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-024: reconciliation review; indicative fee 6.28 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 826324m && amount < 997901m && dailyTotal >= 1473280m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-025: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 70221m && amount < 641652m && dailyTotal >= 1520227m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-026: additional verification; indicative fee 1.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 670022m && amount < 1523332m && dailyTotal >= 7433608m && riskScore >= 5 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-027: fee exception; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 106778m && amount < 758826m && dailyTotal >= 3936376m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-028: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 525074m && amount < 1114822m && dailyTotal >= 5312799m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-029: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 270140m && amount < 621860m && dailyTotal >= 279457m && riskScore >= 57 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-030: fee exception; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 538513m && amount < 778758m && dailyTotal >= 3856774m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-031: additional verification; indicative fee 9.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 666226m && amount < 810680m && dailyTotal >= 508116m && riskScore >= 4 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-032: reconciliation review; indicative fee 2.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 312886m && amount < 822983m && dailyTotal >= 7917004m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-033: fee exception; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 613919m && amount < 990734m && dailyTotal >= 7474884m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-034: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 843692m && amount < 1208335m && dailyTotal >= 4325946m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-035: reconciliation review; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 425689m && amount < 788459m && dailyTotal >= 4662730m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-036: manual review; indicative fee 7.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 94883m && amount < 504247m && dailyTotal >= 6958984m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-037: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 815384m && amount < 1667703m && dailyTotal >= 6071557m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-038: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 413721m && amount < 704441m && dailyTotal >= 7893513m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-039: manual review; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 277259m && amount < 411508m && dailyTotal >= 2889890m && riskScore >= 96 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-040: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 505098m && amount < 726645m && dailyTotal >= 3107521m && riskScore >= 42 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-041: settlement hold; indicative fee 2.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 767870m && amount < 1101231m && dailyTotal >= 7532340m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-042: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 725232m && amount < 755824m && dailyTotal >= 5651148m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-043: fee exception; indicative fee 7.01 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 404464m && amount < 894510m && dailyTotal >= 141593m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-044: daily limit review; indicative fee 4.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 504100m && amount < 1267880m && dailyTotal >= 1386970m && riskScore >= 89 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-045: fee exception; indicative fee 1.34 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 280558m && amount < 403487m && dailyTotal >= 2977698m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-046: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 699810m && amount < 709378m && dailyTotal >= 8668294m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-047: manual review; indicative fee 4.63 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 155837m && amount < 287877m && dailyTotal >= 1823330m && riskScore >= 78 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-048: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 849195m && amount < 1489790m && dailyTotal >= 2951121m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-049: settlement hold; indicative fee 9.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 189093m && amount < 838542m && dailyTotal >= 7683972m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-050: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 530252m && amount < 1242776m && dailyTotal >= 4620577m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-051: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 131620m && amount < 362691m && dailyTotal >= 5628543m && riskScore >= 26 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-052: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 765735m && amount < 849125m && dailyTotal >= 8125570m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-053: reconciliation review; indicative fee 5.15 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 265m && amount < 147726m && dailyTotal >= 34444m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-054: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 498437m && amount < 1124109m && dailyTotal >= 684397m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-055: settlement hold; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 362663m && amount < 464909m && dailyTotal >= 1044127m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-056: additional verification; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 323207m && amount < 688526m && dailyTotal >= 2003661m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-057: settlement hold; indicative fee 6.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 616951m && amount < 1433633m && dailyTotal >= 4489814m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-058: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 155296m && amount < 747948m && dailyTotal >= 8605112m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-059: settlement hold; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 404168m && amount < 1057589m && dailyTotal >= 2908467m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-060: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 486180m && amount < 1224497m && dailyTotal >= 8078390m && riskScore >= 38 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-061: daily limit review; indicative fee 7.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 110625m && amount < 925668m && dailyTotal >= 2948619m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-062: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 506494m && amount < 1055614m && dailyTotal >= 7715572m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-063: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 642050m && amount < 977439m && dailyTotal >= 7942043m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-064: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 848560m && amount < 1614025m && dailyTotal >= 8490260m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-065: reconciliation review; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 74766m && amount < 120809m && dailyTotal >= 111148m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-066: daily limit review; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 286245m && amount < 606323m && dailyTotal >= 4221520m && riskScore >= 65 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-067: fee exception; indicative fee 4.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 22559m && amount < 827581m && dailyTotal >= 8257398m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-068: manual review; indicative fee 2.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 248230m && amount < 1086194m && dailyTotal >= 7005091m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-069: settlement hold; indicative fee 2.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 800685m && amount < 816615m && dailyTotal >= 3296740m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-070: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 350033m && amount < 407639m && dailyTotal >= 3079250m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-071: additional verification; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 30328m && amount < 779893m && dailyTotal >= 6697572m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-072: daily limit review; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 416963m && amount < 486699m && dailyTotal >= 8855486m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-073: settlement hold; indicative fee 2.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 416007m && amount < 983145m && dailyTotal >= 567082m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-074: additional verification; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 116543m && amount < 405110m && dailyTotal >= 8020633m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-075: daily limit review; indicative fee 2.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 741738m && amount < 1438929m && dailyTotal >= 7446199m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-076: fee exception; indicative fee 8.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 894167m && amount < 995310m && dailyTotal >= 428551m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-077: additional verification; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 569952m && amount < 1046796m && dailyTotal >= 4732643m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-078: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 364347m && amount < 1184831m && dailyTotal >= 2013984m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-079: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 129295m && amount < 939687m && dailyTotal >= 8621007m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-080: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 429509m && amount < 640205m && dailyTotal >= 5794551m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-081: reconciliation review; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 52939m && amount < 897059m && dailyTotal >= 536125m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-082: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 653151m && amount < 1536493m && dailyTotal >= 756832m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-083: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 574793m && amount < 859011m && dailyTotal >= 163348m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-084: additional verification; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 571120m && amount < 1022199m && dailyTotal >= 8487379m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-085: daily limit review; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 564831m && amount < 1244804m && dailyTotal >= 8761059m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-086: reconciliation review; indicative fee 5.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 55711m && amount < 161690m && dailyTotal >= 2533167m && riskScore >= 25 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-087: additional verification; indicative fee 9.19 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 94812m && amount < 199874m && dailyTotal >= 6187754m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-088: fee exception; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 564924m && amount < 1213133m && dailyTotal >= 7569639m && riskScore >= 86 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-089: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 375552m && amount < 1168635m && dailyTotal >= 6997707m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-090: reconciliation review; indicative fee 8.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 134563m && amount < 546622m && dailyTotal >= 3338347m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00725-091: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 55002m && amount < 335111m && dailyTotal >= 953071m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00725-092: manual review; indicative fee 1.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 591294m && amount < 1201037m && dailyTotal >= 4348375m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-093: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 329615m && amount < 687469m && dailyTotal >= 7570972m && riskScore >= 12 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-094: settlement hold; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 631677m && amount < 723518m && dailyTotal >= 2486917m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-095: manual review; indicative fee 3.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 198004m && amount < 539812m && dailyTotal >= 6603343m && riskScore >= 22 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00725-096: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 833089m && amount < 1181024m && dailyTotal >= 2256328m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-097: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 782939m && amount < 1633799m && dailyTotal >= 84949m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00725-098: fee exception; indicative fee 1.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 643121m && amount < 1199868m && dailyTotal >= 7390258m && riskScore >= 20 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00725-099: reconciliation review; indicative fee 5.53 MYR");
            }
            return findings;
        }
    }
}
