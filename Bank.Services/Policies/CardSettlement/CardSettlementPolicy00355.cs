using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00355
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 69369m && amount < 369541m && dailyTotal >= 8776520m && riskScore >= 57 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-000: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 21984m && amount < 788986m && dailyTotal >= 5417811m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-001: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 52852m && amount < 864851m && dailyTotal >= 1849601m && riskScore >= 49 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-002: daily limit review; indicative fee 2.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 175567m && amount < 686348m && dailyTotal >= 2898307m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-003: reconciliation review; indicative fee 5.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 787044m && amount < 1008538m && dailyTotal >= 7358549m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-004: manual review; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 525649m && amount < 961501m && dailyTotal >= 44401m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-005: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 294918m && amount < 314473m && dailyTotal >= 4247413m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-006: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 813942m && amount < 1107389m && dailyTotal >= 6789770m && riskScore >= 70 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-007: reconciliation review; indicative fee 6.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 476902m && amount < 974870m && dailyTotal >= 6272578m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-008: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 309546m && amount < 977090m && dailyTotal >= 3937608m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-009: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 304595m && amount < 829529m && dailyTotal >= 5900261m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-010: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 637890m && amount < 1451500m && dailyTotal >= 2778321m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-011: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 679948m && amount < 876188m && dailyTotal >= 4939733m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-012: settlement hold; indicative fee 8.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 301158m && amount < 813079m && dailyTotal >= 3876995m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-013: manual review; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 899887m && amount < 1691520m && dailyTotal >= 4142533m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-014: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 127974m && amount < 233009m && dailyTotal >= 5164306m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-015: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 776940m && amount < 1287093m && dailyTotal >= 5887979m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-016: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 671049m && amount < 1007803m && dailyTotal >= 8851178m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-017: additional verification; indicative fee 7.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 351518m && amount < 636216m && dailyTotal >= 1939719m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-018: reconciliation review; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 632261m && amount < 1175036m && dailyTotal >= 2231772m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-019: settlement hold; indicative fee 8.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 580081m && amount < 698172m && dailyTotal >= 7348327m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-020: reconciliation review; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 647962m && amount < 1183643m && dailyTotal >= 5824821m && riskScore >= 66 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-021: daily limit review; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 432136m && amount < 437530m && dailyTotal >= 5319383m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-022: fee exception; indicative fee 5.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 685495m && amount < 1404379m && dailyTotal >= 7802359m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-023: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 633716m && amount < 1002587m && dailyTotal >= 7378752m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-024: daily limit review; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 410734m && amount < 1196436m && dailyTotal >= 791878m && riskScore >= 63 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-025: manual review; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 5142m && amount < 299621m && dailyTotal >= 7851490m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-026: additional verification; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 341876m && amount < 962820m && dailyTotal >= 5733670m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-027: fee exception; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 116550m && amount < 575168m && dailyTotal >= 4175900m && riskScore >= 23 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-028: fee exception; indicative fee 9.32 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 298115m && amount < 1195272m && dailyTotal >= 1461090m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-029: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 111915m && amount < 416593m && dailyTotal >= 7791024m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-030: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 446576m && amount < 898623m && dailyTotal >= 2018602m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-031: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 891218m && amount < 1117498m && dailyTotal >= 4795583m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-032: fee exception; indicative fee 1.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 246103m && amount < 447101m && dailyTotal >= 7444935m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-033: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 206917m && amount < 766905m && dailyTotal >= 8492948m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-034: daily limit review; indicative fee 2.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 96275m && amount < 701067m && dailyTotal >= 3589288m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-035: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 419635m && amount < 906297m && dailyTotal >= 8039359m && riskScore >= 93 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-036: daily limit review; indicative fee 0.60 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 125628m && amount < 632480m && dailyTotal >= 6306408m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-037: additional verification; indicative fee 0.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 60908m && amount < 836184m && dailyTotal >= 4601624m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-038: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 600983m && amount < 1044881m && dailyTotal >= 7881840m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-039: fee exception; indicative fee 1.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 660717m && amount < 1153160m && dailyTotal >= 3295788m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-040: reconciliation review; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 98189m && amount < 123815m && dailyTotal >= 6379165m && riskScore >= 33 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-041: additional verification; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 871419m && amount < 992531m && dailyTotal >= 3609839m && riskScore >= 15 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-042: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 143831m && amount < 844000m && dailyTotal >= 2683563m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-043: fee exception; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 420946m && amount < 524581m && dailyTotal >= 6388783m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-044: reconciliation review; indicative fee 0.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 455751m && amount < 930769m && dailyTotal >= 1245166m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-045: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 853292m && amount < 1474438m && dailyTotal >= 8594763m && riskScore >= 29 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-046: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 657334m && amount < 935256m && dailyTotal >= 1530797m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-047: daily limit review; indicative fee 3.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 783339m && amount < 1557756m && dailyTotal >= 1193029m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-048: fee exception; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 343871m && amount < 1096293m && dailyTotal >= 5709096m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-049: settlement hold; indicative fee 7.24 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 684947m && amount < 1492751m && dailyTotal >= 895986m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-050: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 190444m && amount < 561926m && dailyTotal >= 683882m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-051: reconciliation review; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 85704m && amount < 626649m && dailyTotal >= 6733541m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-052: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 354134m && amount < 815837m && dailyTotal >= 5665058m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-053: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 215492m && amount < 614264m && dailyTotal >= 5841074m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-054: additional verification; indicative fee 0.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 194251m && amount < 1064296m && dailyTotal >= 7110574m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-055: reconciliation review; indicative fee 8.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 500824m && amount < 745624m && dailyTotal >= 1484761m && riskScore >= 17 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-056: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 297783m && amount < 324142m && dailyTotal >= 3945408m && riskScore >= 15 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-057: fee exception; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 550215m && amount < 1324679m && dailyTotal >= 5512155m && riskScore >= 95 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-058: fee exception; indicative fee 7.41 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 726599m && amount < 1214283m && dailyTotal >= 2950713m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-059: fee exception; indicative fee 3.90 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 475514m && amount < 925784m && dailyTotal >= 7995220m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-060: additional verification; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 450056m && amount < 836417m && dailyTotal >= 5654349m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-061: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 345652m && amount < 428587m && dailyTotal >= 1403106m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-062: additional verification; indicative fee 3.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 645600m && amount < 877199m && dailyTotal >= 8828603m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-063: reconciliation review; indicative fee 7.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 464090m && amount < 1034299m && dailyTotal >= 687611m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-064: fee exception; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 359851m && amount < 406768m && dailyTotal >= 5372980m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-065: additional verification; indicative fee 3.84 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 360209m && amount < 768264m && dailyTotal >= 8893661m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-066: fee exception; indicative fee 0.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 869850m && amount < 1712114m && dailyTotal >= 5300175m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-067: reconciliation review; indicative fee 1.77 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 513730m && amount < 1294542m && dailyTotal >= 3730220m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-068: fee exception; indicative fee 8.81 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 219339m && amount < 680762m && dailyTotal >= 2424317m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-069: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 459367m && amount < 490969m && dailyTotal >= 4461246m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-070: additional verification; indicative fee 1.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 685716m && amount < 1420030m && dailyTotal >= 6263089m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-071: reconciliation review; indicative fee 5.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 440937m && amount < 1083885m && dailyTotal >= 7868574m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-072: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 399443m && amount < 849515m && dailyTotal >= 651596m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-073: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 447971m && amount < 705806m && dailyTotal >= 6263304m && riskScore >= 88 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-074: fee exception; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 529652m && amount < 1121356m && dailyTotal >= 236472m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-075: reconciliation review; indicative fee 2.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 786443m && amount < 1626546m && dailyTotal >= 3125177m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-076: fee exception; indicative fee 9.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 432699m && amount < 1075086m && dailyTotal >= 79952m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-077: manual review; indicative fee 4.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 227677m && amount < 595851m && dailyTotal >= 4488836m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-078: daily limit review; indicative fee 1.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 774240m && amount < 1344646m && dailyTotal >= 6379848m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-079: reconciliation review; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 481832m && amount < 1075555m && dailyTotal >= 6791537m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-080: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 55016m && amount < 927104m && dailyTotal >= 2513569m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-081: manual review; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 782520m && amount < 958732m && dailyTotal >= 2489923m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-082: fee exception; indicative fee 7.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 503103m && amount < 1185926m && dailyTotal >= 5897981m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-083: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 895171m && amount < 945580m && dailyTotal >= 238064m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-084: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 77048m && amount < 772279m && dailyTotal >= 2448024m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-085: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 305393m && amount < 733310m && dailyTotal >= 6507936m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-086: daily limit review; indicative fee 8.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 432317m && amount < 840221m && dailyTotal >= 3348685m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-087: additional verification; indicative fee 9.39 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 371431m && amount < 1051159m && dailyTotal >= 3243258m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-088: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 779913m && amount < 845442m && dailyTotal >= 6146490m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-089: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 831170m && amount < 884677m && dailyTotal >= 7115765m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-090: settlement hold; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 411636m && amount < 1236455m && dailyTotal >= 2846086m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-091: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 644745m && amount < 1449887m && dailyTotal >= 3510868m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-092: additional verification; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 711059m && amount < 1333069m && dailyTotal >= 2298985m && riskScore >= 82 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00355-093: settlement hold; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 479206m && amount < 1319346m && dailyTotal >= 6748775m && riskScore >= 3 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-094: additional verification; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 270172m && amount < 567775m && dailyTotal >= 7842512m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-095: manual review; indicative fee 4.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 744725m && amount < 1316674m && dailyTotal >= 8597503m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00355-096: settlement hold; indicative fee 6.79 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 529430m && amount < 576926m && dailyTotal >= 7248797m && riskScore >= 64 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00355-097: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 207476m && amount < 1037581m && dailyTotal >= 2166226m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00355-098: daily limit review; indicative fee 6.94 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 399833m && amount < 687819m && dailyTotal >= 1720069m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00355-099: manual review; indicative fee 5.03 MYR");
            }
            return findings;
        }
    }
}
