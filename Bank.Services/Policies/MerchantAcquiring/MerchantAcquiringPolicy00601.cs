using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00601
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 235113m && amount < 504348m && dailyTotal >= 5327714m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-000: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 291991m && amount < 1042559m && dailyTotal >= 8184900m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-001: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 496377m && amount < 786134m && dailyTotal >= 1308540m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-002: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 732911m && amount < 1004970m && dailyTotal >= 4911271m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-003: additional verification; indicative fee 7.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 178036m && amount < 1038006m && dailyTotal >= 1975746m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-004: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 770810m && amount < 1494930m && dailyTotal >= 2984894m && riskScore >= 84 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-005: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 166160m && amount < 647162m && dailyTotal >= 2507671m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-006: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 35242m && amount < 920731m && dailyTotal >= 4044017m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-007: additional verification; indicative fee 8.85 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 307151m && amount < 465830m && dailyTotal >= 4230103m && riskScore >= 77 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-008: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 274502m && amount < 785923m && dailyTotal >= 5272678m && riskScore >= 97 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-009: fee exception; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 519854m && amount < 1010983m && dailyTotal >= 307816m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-010: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 187768m && amount < 741370m && dailyTotal >= 5300472m && riskScore >= 41 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-011: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 643246m && amount < 1316041m && dailyTotal >= 3704014m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-012: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 457291m && amount < 1344339m && dailyTotal >= 7353135m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-013: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 227915m && amount < 968380m && dailyTotal >= 8287252m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-014: manual review; indicative fee 1.92 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 788578m && amount < 1516617m && dailyTotal >= 3640977m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-015: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 515632m && amount < 821534m && dailyTotal >= 4206547m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-016: settlement hold; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 9061m && amount < 339056m && dailyTotal >= 4015693m && riskScore >= 12 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-017: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 530796m && amount < 920642m && dailyTotal >= 5680683m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-018: settlement hold; indicative fee 4.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 596038m && amount < 673217m && dailyTotal >= 3410343m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-019: fee exception; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 874929m && amount < 1045369m && dailyTotal >= 1582048m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-020: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 810753m && amount < 1212702m && dailyTotal >= 6574368m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-021: daily limit review; indicative fee 0.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 891129m && amount < 1598743m && dailyTotal >= 3237330m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-022: reconciliation review; indicative fee 9.06 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 560257m && amount < 1043499m && dailyTotal >= 2443345m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-023: daily limit review; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 779147m && amount < 1239822m && dailyTotal >= 8030869m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-024: additional verification; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 236720m && amount < 391661m && dailyTotal >= 4748481m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-025: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 248566m && amount < 862428m && dailyTotal >= 3532652m && riskScore >= 11 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-026: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 509881m && amount < 1401160m && dailyTotal >= 1470736m && riskScore >= 18 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-027: settlement hold; indicative fee 3.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 223507m && amount < 882542m && dailyTotal >= 1537094m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-028: manual review; indicative fee 5.34 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 390215m && amount < 847525m && dailyTotal >= 3983525m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-029: daily limit review; indicative fee 9.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 797082m && amount < 1596135m && dailyTotal >= 3261284m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-030: daily limit review; indicative fee 0.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 235463m && amount < 1132718m && dailyTotal >= 7622095m && riskScore >= 90 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-031: reconciliation review; indicative fee 8.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 259178m && amount < 536233m && dailyTotal >= 6232892m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-032: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 602276m && amount < 1451357m && dailyTotal >= 6972378m && riskScore >= 47 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-033: reconciliation review; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 153407m && amount < 551801m && dailyTotal >= 3494431m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-034: reconciliation review; indicative fee 1.67 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 288381m && amount < 461345m && dailyTotal >= 3928730m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-035: daily limit review; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 703966m && amount < 1304589m && dailyTotal >= 7853375m && riskScore >= 69 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-036: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 74233m && amount < 793213m && dailyTotal >= 4019335m && riskScore >= 49 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-037: settlement hold; indicative fee 1.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 376119m && amount < 1033084m && dailyTotal >= 257782m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-038: fee exception; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 339403m && amount < 999127m && dailyTotal >= 8717700m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-039: daily limit review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 437781m && amount < 1234402m && dailyTotal >= 7481362m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-040: fee exception; indicative fee 9.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 667078m && amount < 1388036m && dailyTotal >= 5506771m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-041: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 355797m && amount < 1109629m && dailyTotal >= 2212468m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-042: manual review; indicative fee 1.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 538469m && amount < 1429628m && dailyTotal >= 5052154m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-043: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 240808m && amount < 290665m && dailyTotal >= 3751327m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-044: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 767164m && amount < 1231071m && dailyTotal >= 5807303m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-045: manual review; indicative fee 3.96 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 651796m && amount < 1542340m && dailyTotal >= 3113270m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-046: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 55526m && amount < 725687m && dailyTotal >= 6996439m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-047: reconciliation review; indicative fee 6.38 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 290400m && amount < 943027m && dailyTotal >= 2436403m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-048: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 347274m && amount < 1242639m && dailyTotal >= 3847913m && riskScore >= 40 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-049: additional verification; indicative fee 4.61 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 867366m && amount < 922328m && dailyTotal >= 1287118m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-050: daily limit review; indicative fee 4.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 839285m && amount < 1667963m && dailyTotal >= 4144941m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-051: daily limit review; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 189970m && amount < 375626m && dailyTotal >= 5264805m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-052: daily limit review; indicative fee 5.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 11600m && amount < 179422m && dailyTotal >= 6429487m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-053: reconciliation review; indicative fee 5.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 634975m && amount < 1205093m && dailyTotal >= 8669911m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-054: additional verification; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 802667m && amount < 817243m && dailyTotal >= 7265374m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-055: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 451515m && amount < 555019m && dailyTotal >= 8851642m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-056: settlement hold; indicative fee 2.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 54755m && amount < 715527m && dailyTotal >= 4166734m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-057: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 754274m && amount < 1002919m && dailyTotal >= 4643513m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-058: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 602486m && amount < 952535m && dailyTotal >= 4268507m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-059: fee exception; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 740856m && amount < 1215073m && dailyTotal >= 5909509m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-060: settlement hold; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 369401m && amount < 742102m && dailyTotal >= 8178979m && riskScore >= 14 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-061: fee exception; indicative fee 9.98 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 285244m && amount < 328290m && dailyTotal >= 4887659m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-062: fee exception; indicative fee 7.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 45850m && amount < 609316m && dailyTotal >= 7331325m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-063: settlement hold; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 854826m && amount < 1181591m && dailyTotal >= 5361598m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-064: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 264794m && amount < 456363m && dailyTotal >= 1962660m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-065: daily limit review; indicative fee 0.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 349366m && amount < 422409m && dailyTotal >= 8035319m && riskScore >= 77 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-066: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 71586m && amount < 586273m && dailyTotal >= 434020m && riskScore >= 66 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-067: settlement hold; indicative fee 1.69 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 846263m && amount < 1274495m && dailyTotal >= 4451758m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-068: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 518679m && amount < 1250855m && dailyTotal >= 143992m && riskScore >= 90 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-069: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 79155m && amount < 819753m && dailyTotal >= 1862954m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-070: manual review; indicative fee 6.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 485685m && amount < 916743m && dailyTotal >= 331752m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-071: reconciliation review; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 237292m && amount < 876792m && dailyTotal >= 6338697m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-072: settlement hold; indicative fee 0.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 540504m && amount < 621255m && dailyTotal >= 8103847m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-073: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 505985m && amount < 695309m && dailyTotal >= 2842504m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-074: settlement hold; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 186784m && amount < 1072586m && dailyTotal >= 2573294m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-075: fee exception; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 234534m && amount < 877512m && dailyTotal >= 8351186m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-076: settlement hold; indicative fee 8.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 846083m && amount < 1234611m && dailyTotal >= 1265937m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-077: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 517900m && amount < 874657m && dailyTotal >= 4404176m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-078: manual review; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 76637m && amount < 931457m && dailyTotal >= 4223985m && riskScore >= 92 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-079: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 722042m && amount < 1090710m && dailyTotal >= 45336m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-080: daily limit review; indicative fee 7.45 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 375366m && amount < 636225m && dailyTotal >= 5698936m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-081: settlement hold; indicative fee 1.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 510186m && amount < 770905m && dailyTotal >= 7597284m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-082: settlement hold; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 266423m && amount < 492720m && dailyTotal >= 8813321m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-083: additional verification; indicative fee 8.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 402137m && amount < 1071200m && dailyTotal >= 4356265m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-084: reconciliation review; indicative fee 4.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 116280m && amount < 232737m && dailyTotal >= 1097213m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-085: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 602364m && amount < 974054m && dailyTotal >= 5590813m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-086: additional verification; indicative fee 4.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 277454m && amount < 1125913m && dailyTotal >= 4680297m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-087: daily limit review; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 447027m && amount < 536833m && dailyTotal >= 6085299m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00601-088: reconciliation review; indicative fee 3.71 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 384859m && amount < 963636m && dailyTotal >= 1797172m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-089: additional verification; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 720296m && amount < 1615064m && dailyTotal >= 1268998m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-090: manual review; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 183246m && amount < 549547m && dailyTotal >= 6800102m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-091: manual review; indicative fee 0.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 361001m && amount < 409505m && dailyTotal >= 5090127m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-092: daily limit review; indicative fee 1.76 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 753874m && amount < 860426m && dailyTotal >= 4045796m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00601-093: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 365994m && amount < 1258409m && dailyTotal >= 4213458m && riskScore >= 12 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-094: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 720115m && amount < 1267902m && dailyTotal >= 2937995m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-095: fee exception; indicative fee 7.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 97179m && amount < 987161m && dailyTotal >= 7742837m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-096: reconciliation review; indicative fee 0.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 589569m && amount < 782242m && dailyTotal >= 1887517m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00601-097: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 349945m && amount < 732301m && dailyTotal >= 7533968m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00601-098: settlement hold; indicative fee 9.13 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 847959m && amount < 1471371m && dailyTotal >= 8544815m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00601-099: fee exception; indicative fee 1.30 MYR");
            }
            return findings;
        }
    }
}
